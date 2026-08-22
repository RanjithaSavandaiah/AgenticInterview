using AgenticInterview.Application;
using AgenticInterview.AgenticSystem;
using AgenticInterview.Infrastructure;
using AgenticInterview.Api.Middleware;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using System;

using Serilog;

// Disable inotify reload watcher to avoid instance limit (128) on container platforms
Environment.SetEnvironmentVariable("DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE", "false");
Environment.SetEnvironmentVariable("DOTNET_USE_POLLING_FILE_WATCHER", "true");

// Bootstrap Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/agentic-interview-.txt", rollingInterval: RollingInterval.Day)
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting up AgenticInterview API...");

    var builder = WebApplication.CreateBuilder(args);

    // Render.com / cloud hosting: read PORT from environment variable
    var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("Logs/agentic-interview-.txt", rollingInterval: RollingInterval.Day));

    // Add services to the container.
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddAgenticSystem();

    // Register MediatR for both Application and AgenticSystem assemblies
    builder.Services.AddMediatR(mediatorConfig => {
        mediatorConfig.RegisterServicesFromAssembly(typeof(AgenticInterview.Application.DependencyInjection).Assembly);
        mediatorConfig.RegisterServicesFromAssembly(typeof(AgenticInterview.AgenticSystem.DependencyInjection).Assembly);
    });
    
    // Agentic System dependencies
    builder.Services.AddSingleton<AgenticInterview.AgenticSystem.Memory.IConversationMemoryStore, AgenticInterview.AgenticSystem.Memory.ConversationMemoryStore>();
    builder.Services.AddSingleton<AgenticInterview.AgenticSystem.Core.IBlackboardManager, AgenticInterview.AgenticSystem.Core.BlackboardManager>();
    builder.Services.AddScoped<AgenticInterview.AgenticSystem.Core.ISessionNotifier, AgenticInterview.Api.Hubs.SignalRSessionNotifier>();
    
    builder.Services.AddScoped<System.Collections.Generic.IList<Microsoft.Extensions.AI.AITool>>(serviceProvider => 
    {
        var logger = serviceProvider.GetRequiredService<Microsoft.Extensions.Logging.ILoggerFactory>().CreateLogger(typeof(AgenticInterview.AgenticSystem.McpTools.InterviewMcpToolFactory));
        return AgenticInterview.AgenticSystem.McpTools.InterviewMcpToolFactory.CreateAllTools(logger, serviceProvider);
    });

    // Cookie-based authentication (zero-cost, no external auth provider)
    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            options.Cookie.Name = "AgenticInterview.Auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
            options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
                ? Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest
                : Microsoft.AspNetCore.Http.CookieSecurePolicy.Always;
            options.ExpireTimeSpan = TimeSpan.FromDays(30);
            options.SlidingExpiration = true;
            // Return 401 JSON instead of redirect for API calls
            options.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = 401;
                return System.Threading.Tasks.Task.CompletedTask;
            };
            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = 403;
                return System.Threading.Tasks.Task.CompletedTask;
            };
        });

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        // Disable the automatic model-state validation that [ApiController] adds.
        // It was silently returning ValidationProblemDetails for IFormFile uploads
        // before the controller action body could run its own explicit checks.
        options.SuppressModelStateInvalidFilter = true;
    });

// Configure form options for multipart file uploads
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 52_428_800; // 50 MB
    options.ValueLengthLimit = 10_485_760; // 10 MB
    options.MultipartHeadersLengthLimit = 32_768; // 32 KB
});

// Configure Kestrel request body size limit
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 52_428_800; // 50 MB
});


builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(swaggerConfig =>
{
    swaggerConfig.OperationFilter<AgenticInterview.Api.Swagger.IdempotencyHeaderOperationFilter>();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("StrictCorsPolicy", policy =>
    {
        policy.WithOrigins(
                "http://localhost:4200", "https://localhost:4200",
                "http://127.0.0.1:4200", "https://127.0.0.1:4200",  // Dev
                "http://localhost:8080", "https://localhost:8080",
                "http://127.0.0.1:8080", "https://127.0.0.1:8080"   // Docker local
              )
              .SetIsOriginAllowedToAllowWildcardSubdomains()
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
    // Production: allow any origin (single-container serves both SPA + API)
    options.AddPolicy("ProductionCorsPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("GlobalLimiter", limiterOptions =>
    {
        limiterOptions.PermitLimit = 100;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 2;
    });
});

var app = builder.Build();

// Serilog request logging should be early in the pipeline to capture all requests
app.UseSerilogRequestLogging();

// Global exception handler - catches unhandled exceptions and returns structured errors
app.UseGlobalExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("StrictCorsPolicy");
}
else
{
    app.UseHsts();
    // In production, serve the Angular SPA from wwwroot
    app.UseDefaultFiles();
    app.UseStaticFiles();
    app.UseCors("ProductionCorsPolicy");
}

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Subscription limit enforcement (checks daily limits for free users)
app.UseSubscriptionLimits();

app.MapControllers().RequireRateLimiting("GlobalLimiter");
app.MapHub<AgenticInterview.Api.Hubs.HrDashboardHub>("/hrhub").RequireRateLimiting("GlobalLimiter");

// SPA fallback: for production, any unmatched route serves index.html
if (!app.Environment.IsDevelopment())
{
    app.MapFallbackToFile("index.html");
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AgenticInterview.Infrastructure.Persistence.ApplicationDbContext>();
    context.Database.EnsureCreated();

    // Ensure Users table exists even when using existing SQLite database file
    context.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS ""Users"" (
            ""Id"" TEXT NOT NULL CONSTRAINT ""PK_Users"" PRIMARY KEY,
            ""Email"" TEXT NOT NULL,
            ""DisplayName"" TEXT NOT NULL,
            ""PasswordHash"" TEXT NOT NULL,
            ""Tier"" TEXT NOT NULL DEFAULT 'Free',
            ""SubscriptionExpiresAt"" TEXT NULL,
            ""InterviewsUsedToday"" INTEGER NOT NULL DEFAULT 0,
            ""LastInterviewDate"" TEXT NOT NULL,
            ""CreatedAtUtc"" TEXT NOT NULL,
            ""ModifiedAtUtc"" TEXT NULL
        );
        CREATE UNIQUE INDEX IF NOT EXISTS ""IX_Users_Email"" ON ""Users"" (""Email"");
    ");

    // Ensure UserId column exists on InterviewSessions without triggering DbCommand error logs
    try
    {
        var connection = context.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
        {
            connection.Open();
        }
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "PRAGMA table_info(\"InterviewSessions\");";
        var hasUserId = false;
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                var colName = reader.GetString(1);
                if (string.Equals(colName, "UserId", StringComparison.OrdinalIgnoreCase))
                {
                    hasUserId = true;
                    break;
                }
            }
        }
        if (!hasUserId)
        {
            using var alterCmd = connection.CreateCommand();
            alterCmd.CommandText = "ALTER TABLE \"InterviewSessions\" ADD COLUMN \"UserId\" TEXT NULL;";
            alterCmd.ExecuteNonQuery();
        }
    }
    catch
    {
        // Safe fallback
    }

    await AgenticInterview.Infrastructure.Data.QuestionBankSeeder.SeedAsync(context);
    await AgenticInterview.Infrastructure.DataSeeding.DemoDataSeeder.SeedDemoDataAsync(context);
}

app.Run();

}
catch (Exception exception)
{
    Log.Fatal(exception, "AgenticInterview API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
