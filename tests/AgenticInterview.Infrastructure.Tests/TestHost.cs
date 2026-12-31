using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Interfaces;
using AgenticInterview.Domain.ValueObjects;
using AgenticInterview.Infrastructure.Persistence;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AgenticInterview.Infrastructure.Tests;

/// <summary>The infrastructure layer with real SQLite databases in a temporary directory.</summary>
public sealed class TestHost : IAsyncDisposable
{
    public static readonly DateTimeOffset Now = new(2026, 3, 10, 9, 0, 0, TimeSpan.Zero);

    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"infrastructure-tests-{Guid.NewGuid():N}");

    private TestHost(Dictionary<string, string?>? settings)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = $"Data Source={Path.Combine(_directory, "app.db")}",
                ["ConnectionStrings:VectorDbConnection"] = $"Data Source={Path.Combine(_directory, "vectors.db")}",
                ["AI:Mode"] = "Offline"
            })
            .AddInMemoryCollection(settings)
            .Build();

        var environment = new Mock<IHostEnvironment>();
        environment.SetupGet(host => host.EnvironmentName).Returns("Testing");

        Services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IConfiguration>(configuration)
            .AddSingleton(environment.Object)
            .AddSingleton(Publisher.Object)
            .AddInfrastructure(configuration)
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }

    public ServiceProvider Services { get; }

    public Mock<IPublisher> Publisher { get; } = new();

    public static async Task<TestHost> StartAsync(Dictionary<string, string?>? settings = null)
    {
        var host = new TestHost(settings);
        await host.InitializeDatabaseAsync();
        return host;
    }

    public Task InitializeDatabaseAsync() =>
        Services.GetServices<IHostedService>().OfType<DatabaseInitializer>().Single().StartAsync(CancellationToken.None);

    /// <summary>Runs one unit of work in its own scope, as a request would.</summary>
    public async Task<T> InScopeAsync<T>(Func<IServiceProvider, Task<T>> work)
    {
        await using var scope = Services.CreateAsyncScope();
        return await work(scope.ServiceProvider);
    }

    public Task<InterviewSession> AddInterviewAsync(
        DateTimeOffset? createdAt = null, Guid? userId = null, Guid? requestId = null) => InScopeAsync(async services =>
    {
        var time = createdAt ?? Now;
        var user = new AppUser($"{Guid.NewGuid():N}@example.com", "Ada", "hash", time);
        var candidate = new CandidateProfile("Ada", user.Email, "Resume", time);
        var job = new JobDescriptionProfile("Developer", "Job", time);
        var session = new InterviewSession(userId ?? user.Id, candidate.Id, job.Id, new InterviewConfiguration(30, 3), time, requestId);

        if (userId is null)
        {
            services.GetRequiredService<IUserRepository>().Add(user);
        }

        services.GetRequiredService<IRepository<CandidateProfile>>().Add(candidate);
        services.GetRequiredService<IRepository<JobDescriptionProfile>>().Add(job);
        services.GetRequiredService<IInterviewRepository>().Add(session);
        await services.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
        return session;
    });

    /// <summary>Loads an interview, changes it and saves it.</summary>
    public Task<InterviewSession> UpdateInterviewAsync(Guid id, Action<InterviewSession> change) => InScopeAsync(async services =>
    {
        var session = (await services.GetRequiredService<IInterviewRepository>().GetByIdAsync(id))!;
        change(session);
        await services.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
        return session;
    });

    public async ValueTask DisposeAsync()
    {
        await Services.DisposeAsync();
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
