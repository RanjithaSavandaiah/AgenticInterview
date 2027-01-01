using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Events;
using AgenticInterview.Domain.Interfaces;
using AgenticInterview.Domain.ValueObjects;
using AgenticInterview.Infrastructure.Persistence;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Npgsql;

namespace AgenticInterview.Infrastructure.Tests;

public sealed class SqlitePersistenceTests : PersistenceTests
{
    [Fact]
    public async Task A_database_in_the_working_directory_needs_no_folder()
    {
        await using var host = await TestHost.StartAsync(new() { ["ConnectionStrings:VectorDbConnection"] = "Data Source=vectors.db" });

        var initializer = host.Services.GetServices<IHostedService>().OfType<DatabaseInitializer>().Single();
        await initializer.StopAsync(CancellationToken.None);
    }

    [Theory]
    [InlineData("Data Source=data/interviews.db")]
    [InlineData("Database=interviews;Username=user;Password=secret")]
    [InlineData("https://user:secret@example.com/interviews")]
    [InlineData("postgres://user:secret@example.com/interviews?unknown=1")]
    [InlineData("postgres://user:secret@example.com/interviews?sslmode")]
    public async Task Postgres_needs_a_matching_connection_string(string connection)
    {
        var exception = await Assert.ThrowsAsync<OptionsValidationException>(() => TestHost.StartAsync(new()
        {
            ["Database:Provider"] = "Postgres",
            ["ConnectionStrings:DefaultConnection"] = connection
        }));

        Assert.Contains("Host=", exception.Message);
        Assert.DoesNotContain("secret", exception.Message);
    }
}

public sealed class PostgresPersistenceTests(PostgresServer server) : PersistenceTests, IClassFixture<PostgresServer>
{
    protected override Dictionary<string, string?> Database => new()
    {
        ["Database:Provider"] = "Postgres",
        ["ConnectionStrings:DefaultConnection"] = server.NewDatabase()
    };

    [Theory]
    [InlineData(
        "postgresql://ada:p%40ss:word@ep-cool-name.eu-central-1.aws.neon.tech/interviews?sslmode=require&channel_binding=require",
        "Host=ep-cool-name.eu-central-1.aws.neon.tech;Port=5432;Database=interviews;Username=ada;Password=p@ss:word;SSL Mode=Require;Channel Binding=Require")]
    [InlineData(
        " postgres://ada@localhost:6543/interviews?sslmode=verify-full\n",
        "Host=localhost;Port=6543;Database=interviews;Username=ada;SSL Mode=VerifyFull")]
    [InlineData("Host=localhost;Database=interviews", "Host=localhost;Database=interviews")]
    public void Both_forms_of_a_connection_string_are_understood(string value, string expected) =>
        Assert.Equal(new NpgsqlConnectionStringBuilder(expected), new NpgsqlConnectionStringBuilder(PostgresConnectionString.Normalize(value)));

    [Fact]
    public async Task The_address_shown_by_a_provider_connects()
    {
        var database = new NpgsqlConnectionStringBuilder(server.NewDatabase());
        var address = $"postgresql://{database.Username}:{database.Password}@{database.Host}:{database.Port}/{database.Database}";

        await using var host = await TestHost.StartAsync(new()
        {
            ["Database:Provider"] = "Postgres",
            ["ConnectionStrings:DefaultConnection"] = address
        });

        Assert.NotEmpty(await host.Services.GetRequiredService<IQuestionBank>().GetQuestionsAsync());
    }

    [Fact]
    public async Task Cookies_stay_valid_after_a_deployment()
    {
        var database = Database;
        string cookie;
        await using (var before = await TestHost.StartAsync(database))
        {
            cookie = ProtectorOf(before).Protect("session");
        }

        await using var after = await TestHost.StartAsync(database);

        Assert.Equal("session", ProtectorOf(after).Unprotect(cookie));

        static IDataProtector ProtectorOf(TestHost host) =>
            host.Services.GetRequiredService<IDataProtectionProvider>().CreateProtector("test");
    }
}

/// <summary>Everything the application expects of its database, whichever engine is configured.</summary>
public abstract class PersistenceTests : IAsyncLifetime
{
    private TestHost _host = null!;

    protected virtual Dictionary<string, string?> Database => [];

    public async ValueTask InitializeAsync() => _host = await TestHost.StartAsync(Database);

    [Fact]
    public async Task The_migrations_match_the_model() =>
        Assert.False(await _host.InScopeAsync(services =>
            Task.FromResult(services.GetRequiredService<ApplicationDbContext>().Database.HasPendingModelChanges())));

    [Fact]
    public async Task An_interview_survives_a_round_trip()
    {
        var id = (await _host.AddInterviewAsync()).Id;
        var evaluation = new InterviewEvaluation(80, 60, "Hire");
        var review = new AnswerReview(1, "Why?", "Because.", 50, "Say more.", "Because", "Because of the load.");
        var topic = new LearningPoint(LearningPointKind.PracticeTopic, "Reasons");
        TranscriptEntry[] transcript =
        [
            new("Moderator", "Welcome", TestHost.Now, SpokenSeconds: 3),
            new("Fact Checker", "Wrong", TestHost.Now.AddSeconds(1), TranscriptAudience.Recruiters)
        ];

        // One request per change, because that is how strikes used to get lost.
        await _host.UpdateInterviewAsync(id, session => session.Start(TestHost.Now));
        await _host.UpdateInterviewAsync(id, session => session.RecordIncident(ProctoringViolationType.Copy, TestHost.Now));
        await _host.UpdateInterviewAsync(id, session => session.RecordIncident(ProctoringViolationType.Paste, TestHost.Now));
        await _host.UpdateInterviewAsync(id, session => session.ExplainIncidents([session.Incidents.First().Id], "Copied text."));
        await _host.UpdateInterviewAsync(id, session =>
        {
            session.ArchiveTranscript(transcript);
            session.Complete(new InterviewDebrief(evaluation, [review], [topic]), TestHost.Now.AddMinutes(20));
        });

        var details = await _host.InScopeAsync(services => services.GetRequiredService<IInterviewRepository>().FindDetailsAsync(id));

        var session = details!.Session;
        Assert.Equal(("Ada", "Developer"), (details.Candidate.Name, details.Job.Title));
        Assert.Equal(InterviewSessionStatus.Completed, session.Status);
        Assert.Equal((TestHost.Now, TestHost.Now.AddMinutes(20)), (session.StartedAtUtc, session.EndedAtUtc));
        Assert.Equal(evaluation, session.Evaluation);
        Assert.Equal(new InterviewConfiguration(30, 3), session.Configuration);
        Assert.Equal(transcript, session.Transcript);
        Assert.Equal([review], session.AnswerReviews);
        Assert.Equal([topic], session.LearningPoints);
        Assert.Equal(2, session.Incidents.Count);
        Assert.Single(session.Incidents, incident => incident.Analysis == "Copied text.");
    }

    [Fact]
    public async Task The_third_strike_terminates_across_requests()
    {
        var id = (await _host.AddInterviewAsync()).Id;
        await _host.UpdateInterviewAsync(id, session => session.Start(TestHost.Now));

        for (var i = 0; i < 3; i++)
        {
            await _host.UpdateInterviewAsync(id, session => session.RecordIncident(ProctoringViolationType.TabSwitch, TestHost.Now));
        }

        var session = await _host.UpdateInterviewAsync(id, _ => { });
        Assert.Equal(InterviewSessionStatus.Terminated, session.Status);
    }

    [Fact]
    public async Task Events_are_published_after_saving()
    {
        var saved = false;
        _host.Publisher
            .Setup(publisher => publisher.Publish(It.IsAny<IDomainEvent>(), It.IsAny<CancellationToken>()))
            .Returns<IDomainEvent, CancellationToken>(async (domainEvent, _) =>
                saved = await _host.InScopeAsync(async services =>
                    await services.GetRequiredService<IInterviewRepository>().FindOwnerAsync(((InterviewCreatedEvent)domainEvent).SessionId) is not null));

        await _host.AddInterviewAsync();

        Assert.True(saved);
    }

    [Fact]
    public async Task Concurrent_changes_are_detected()
    {
        var id = (await _host.AddInterviewAsync()).Id;

        await Assert.ThrowsAsync<ConflictException>(() => _host.InScopeAsync(async services =>
        {
            var session = await services.GetRequiredService<IInterviewRepository>().GetByIdAsync(id);
            await _host.UpdateInterviewAsync(id, other => other.Start(TestHost.Now));

            session!.Terminate("Too late", TestHost.Now);
            await services.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
            return true;
        }));
    }

    [Fact]
    public async Task Parallel_starts_on_a_new_day_cannot_share_one_interview()
    {
        var tomorrow = TestHost.Now.AddDays(1);
        await AddUserAsync("ada@example.com");
        await UseInterviewAsync(TestHost.Now);

        // The counter is 1 before and after the first interview of the next day.
        await Assert.ThrowsAsync<ConflictException>(() => UseInterviewAsync(tomorrow, meanwhile: () => UseInterviewAsync(tomorrow)));

        Task<bool> UseInterviewAsync(DateTimeOffset now, Func<Task>? meanwhile = null) => _host.InScopeAsync(async services =>
        {
            var user = await services.GetRequiredService<IUserRepository>().FindByEmailAsync("ada@example.com");
            await (meanwhile?.Invoke() ?? Task.CompletedTask);
            var isAllowed = user!.TryUseInterview(now);
            await services.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
            return isAllowed;
        });
    }

    [Fact]
    public async Task Events_are_published_even_if_the_client_disconnects_after_the_commit()
    {
        using var request = new CancellationTokenSource();
        await _host.InScopeAsync(async services =>
        {
            var id = (await _host.AddInterviewAsync()).Id;
            var session = await services.GetRequiredService<IInterviewRepository>().GetByIdAsync(id);
            session!.Start(TestHost.Now);
            await services.GetRequiredService<IUnitOfWork>().SaveChangesAsync(request.Token);
            return true;
        });

        _host.Publisher.Verify(publisher => publisher.Publish(It.IsAny<IDomainEvent>(), CancellationToken.None), Times.Exactly(2));
        _host.Publisher.Verify(publisher => publisher.Publish(It.IsAny<IDomainEvent>(), request.Token), Times.Never);
    }

    [Fact]
    public async Task Emails_are_unique()
    {
        await AddUserAsync("ada@example.com");

        await Assert.ThrowsAsync<ConflictException>(() => AddUserAsync("ada@example.com"));
        Assert.NotNull(await FindUserAsync("ada@example.com"));
        Assert.Null(await FindUserAsync("grace@example.com"));
    }

    [Fact]
    public async Task Other_database_errors_are_not_disguised() =>
        await Assert.ThrowsAsync<DbUpdateException>(() => _host.InScopeAsync(async services =>
        {
            var configuration = new InterviewConfiguration(30, 3);
            services.GetRequiredService<IInterviewRepository>().Add(
                new InterviewSession(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), configuration, TestHost.Now));
            await services.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
            return true;
        }));

    [Fact]
    public async Task Lookups_for_unknown_ids_return_nothing()
    {
        var interviews = _host.InScopeAsync(async services =>
        {
            var repository = services.GetRequiredService<IInterviewRepository>();
            Assert.Null(await repository.GetByIdAsync(Guid.NewGuid()));
            Assert.Null(await repository.FindDetailsAsync(Guid.NewGuid()));
            Assert.Null(await repository.FindOwnerAsync(Guid.NewGuid()));
            return await services.GetRequiredService<IRepository<CandidateProfile>>().GetByIdAsync(Guid.NewGuid());
        });

        Assert.Null(await interviews);
    }

    [Fact]
    public async Task Open_interviews_are_listed_newest_first()
    {
        var old = await _host.AddInterviewAsync(TestHost.Now.AddHours(-5));
        var recent = await _host.AddInterviewAsync();
        var ended = await _host.AddInterviewAsync();
        await _host.UpdateInterviewAsync(ended.Id, session => session.Terminate("Done", TestHost.Now));

        var (active, stale) = await _host.InScopeAsync(async services =>
        {
            var repository = services.GetRequiredService<IInterviewRepository>();
            return (await repository.ListActiveAsync(), await repository.ListStaleAsync(TestHost.Now.AddHours(-3)));
        });

        Assert.Equal([recent.Id, old.Id], active.Select(interview => interview.SessionId));
        Assert.Equal(("Ada", "Developer", 0), (active[0].CandidateName, active[0].JobTitle, active[0].StrikeCount));
        Assert.Equal([old.Id], stale.Select(session => session.Id));
    }

    [Fact]
    public async Task The_history_of_a_user_is_listed_newest_first_with_topics_to_practice()
    {
        var old = await _host.AddInterviewAsync(TestHost.Now.AddDays(-2));
        var recent = await _host.AddInterviewAsync(TestHost.Now, old.UserId);
        await _host.AddInterviewAsync();
        await FinishAsync(old, "Kafka", "SQL");
        await FinishAsync(recent, "sql", "Testing");

        await _host.InScopeAsync(async services =>
        {
            var repository = services.GetRequiredService<IInterviewRepository>();
            var history = await repository.ListRecentAsync(old.UserId, 10);
            Assert.Equal([recent.Id, old.Id], history.Select(interview => interview.SessionId));
            Assert.Equal((74, "Developer", InterviewFocus.Mixed), (history[0].Evaluation!.CompositeScore, history[0].JobTitle, history[0].Focus));
            Assert.Single(await repository.ListRecentAsync(old.UserId, 1));

            var topics = await repository.ListPracticeTopicsAsync(old.UserId, 3);
            Assert.Equal(["Kafka", "sql", "Testing"], topics.Order(StringComparer.OrdinalIgnoreCase));
            return true;
        });

        Task FinishAsync(InterviewSession interview, params string[] topics) => _host.UpdateInterviewAsync(interview.Id, session =>
        {
            session.Start(TestHost.Now);
            session.Complete(
                new InterviewDebrief(
                    new InterviewEvaluation(80, 60, "Hire"), [], [.. topics.Select(topic => new LearningPoint(LearningPointKind.PracticeTopic, topic))]),
                TestHost.Now);
        });
    }

    [Fact]
    public async Task Deleting_an_interview_leaves_nothing_behind()
    {
        var expired = await _host.AddInterviewAsync(TestHost.Now.AddDays(-31));
        var kept = await _host.AddInterviewAsync(TestHost.Now, expired.UserId);
        await _host.UpdateInterviewAsync(expired.Id, session =>
        {
            session.Start(TestHost.Now);
            session.RecordIncident(ProctoringViolationType.Copy, TestHost.Now);
            session.ArchiveTranscript([new("Candidate", "Hello", TestHost.Now)]);
        });

        await DeleteAsync(repository => repository.ListCreatedBeforeAsync(TestHost.Now.AddDays(-30), 10));
        Assert.Equal((1, 1, 0), await CountAsync());

        await DeleteAsync(repository => repository.ListByUserAsync(kept.UserId), alsoUser: true);
        Assert.Equal((0, 0, 0), await CountAsync());

        Task<bool> DeleteAsync(Func<IInterviewRepository, Task<IReadOnlyList<InterviewSession>>> select, bool alsoUser = false) =>
            _host.InScopeAsync(async services =>
            {
                var repository = services.GetRequiredService<IInterviewRepository>();
                await repository.RemoveAsync(await select(repository));
                if (alsoUser)
                {
                    var users = services.GetRequiredService<IUserRepository>();
                    users.Remove((await users.GetByIdAsync(kept.UserId))!);
                }

                await services.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
                return true;
            });

        Task<(int, int, int)> CountAsync() => _host.InScopeAsync(async services =>
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            return (await context.Candidates.CountAsync(), await context.JobDescriptions.CountAsync(), await context.Set<ProctoringIncident>().CountAsync());
        });
    }

    [Fact]
    public async Task A_request_can_only_create_one_interview()
    {
        var requestId = Guid.NewGuid();
        var first = await _host.AddInterviewAsync(requestId: requestId);

        await Assert.ThrowsAsync<ConflictException>(() => _host.AddInterviewAsync(userId: first.UserId, requestId: requestId));
        await _host.AddInterviewAsync(requestId: requestId);

        Assert.Equal(first.Id, await _host.InScopeAsync(services =>
            services.GetRequiredService<IInterviewRepository>().FindByRequestAsync(first.UserId, requestId)));
    }

    [Fact]
    public async Task Questions_are_seeded_once_and_then_cached()
    {
        await _host.InitializeDatabaseAsync();
        var bank = _host.Services.GetRequiredService<IQuestionBank>();
        var questions = await bank.GetQuestionsAsync();
        Assert.Equal(18, questions.Count);

        await _host.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>().Questions.ExecuteDeleteAsync());

        Assert.Equal(questions, await bank.GetQuestionsAsync());
    }

    [Fact]
    public async Task The_recruiter_role_follows_the_configuration()
    {
        await using var host = await TestHost.StartAsync(new(Database) { ["Access:RecruiterEmails:0"] = " Grace@Example.com " });
        await AddUserAsync("grace@example.com", host);
        await AddUserAsync("former@example.com", host, UserRole.Recruiter);

        await host.InitializeDatabaseAsync();

        Assert.Equal(UserRole.Recruiter, (await FindUserAsync("grace@example.com", host))!.Role);
        Assert.Equal(UserRole.Candidate, (await FindUserAsync("former@example.com", host))!.Role);
    }

    public ValueTask DisposeAsync() => _host.DisposeAsync();

    private Task<bool> AddUserAsync(string email, TestHost? host = null, UserRole role = UserRole.Candidate) =>
        (host ?? _host).InScopeAsync(async services =>
        {
            var user = new AppUser(email, "Name", "hash", TestHost.Now);
            user.AssignRole(role);
            services.GetRequiredService<IUserRepository>().Add(user);
            await services.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
            return true;
        });

    private Task<AppUser?> FindUserAsync(string email, TestHost? host = null) =>
        (host ?? _host).InScopeAsync(services => services.GetRequiredService<IUserRepository>().FindByEmailAsync(email));
}
