using System.Text.Json.Serialization;
using AgenticInterview.AgenticSystem;
using AgenticInterview.Api.Errors;
using AgenticInterview.Api.Hosting;
using AgenticInterview.Api.Realtime;
using AgenticInterview.Api.Security;
using AgenticInterview.Application;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Infrastructure;
using AgenticInterview.Infrastructure.Persistence;
using Microsoft.AspNetCore.SignalR;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Set by the hosting platform; locally the launch profile decides.
if (builder.Configuration["PORT"] is { Length: > 0 } port)
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 1024 * 1024);
builder.Services.AddSerilog(logging => logging.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAgenticSystem();

builder.Services.AddApiSecurity(builder.Configuration, builder.Environment);
builder.Services.AddSpaHosting();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks().AddDbContextCheck<ApplicationDbContext>();

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSignalR(options => options.AddFilter<HubExceptionFilter>())
    .AddJsonProtocol(options => options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddSingleton<IInterviewNotifier, SignalRInterviewNotifier>();

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseSecurityHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Static content is public, so it is served before authorization.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Agentic Interview"));
}

app.UseSpaFiles();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.MapControllers();
app.MapHub<InterviewHub>(InterviewHub.Route);
app.MapHealthChecks("/health").AllowAnonymous().DisableRateLimiting();
app.MapPages();

await app.RunAsync();
