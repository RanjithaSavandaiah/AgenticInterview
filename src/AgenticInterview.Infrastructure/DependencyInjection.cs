using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Interfaces;
using AgenticInterview.Infrastructure.ArtificialIntelligence;
using AgenticInterview.Infrastructure.Documents;
using AgenticInterview.Infrastructure.Observability;
using AgenticInterview.Infrastructure.Options;
using AgenticInterview.Infrastructure.Persistence;
using AgenticInterview.Infrastructure.Reports;
using AgenticInterview.Infrastructure.Security;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AgenticInterview.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>()
            .BindConfiguration(DatabaseOptions.SectionName)
            .BindConfiguration(DatabaseOptions.ConnectionStringsSection)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<AccessOptions>().BindConfiguration(AccessOptions.SectionName);

        services.AddDatabase(configuration.GetValue<DatabaseProvider>($"{DatabaseOptions.SectionName}:{nameof(DatabaseOptions.Provider)}"));
        services.AddHostedService<DatabaseInitializer>();
        services.AddDataProtection().PersistKeysToDbContext<ApplicationDbContext>();

        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IInterviewRepository, InterviewRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Uses an IDistributedCache as second level as soon as one is registered.
        services.AddHybridCache();
        services.AddSingleton<IQuestionBank, QuestionBank>();

        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IDocumentTextExtractor, DocumentTextExtractor>();
        services.AddSingleton<IReportRenderer, PdfReportRenderer>();

        services.AddArtificialIntelligence();
        services.AddObservability(configuration);
        return services;
    }

    private static void AddDatabase(this IServiceCollection services, DatabaseProvider provider)
    {
        if (provider == DatabaseProvider.Postgres)
        {
            // Managed databases drop connections during maintenance and take a moment to wake up.
            services.AddDbContext<ApplicationDbContext, PostgresDbContext>((services, options) =>
                options.UseNpgsql(PostgresConnectionString.Normalize(ConnectionString(services)), postgres => postgres.EnableRetryOnFailure()));
        }
        else
        {
            services.AddDbContext<ApplicationDbContext>((provider, options) => options.UseSqlite(ConnectionString(provider)));
        }
    }

    private static string ConnectionString(IServiceProvider provider) =>
        provider.GetRequiredService<IOptions<DatabaseOptions>>().Value.DefaultConnection;
}
