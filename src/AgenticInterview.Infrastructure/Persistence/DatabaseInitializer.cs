using AgenticInterview.Domain.Enums;
using AgenticInterview.Infrastructure.Options;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace AgenticInterview.Infrastructure.Persistence;

/// <summary>Brings the database up to date before the application accepts requests.</summary>
internal sealed class DatabaseInitializer(
    IServiceScopeFactory scopes,
    IOptions<DatabaseOptions> database,
    IOptions<AccessOptions> access) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        CreateDirectoryFor(database.Value.VectorDbConnection);

        await using var scope = scopes.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        if (context.Database.IsSqlite())
        {
            CreateDirectoryFor(database.Value.DefaultConnection);
        }

        await context.Database.MigrateAsync(cancellationToken);

        if (context.Database.IsSqlite())
        {
            // Write-ahead logging lets readers continue while an interview is being saved.
            await context.Database.ExecuteSqlRawAsync("PRAGMA journal_mode = WAL;", cancellationToken);
        }

        if (!await context.Questions.AnyAsync(cancellationToken))
        {
            context.Questions.AddRange(QuestionBankSeed.Create());
        }

        await AssignRecruitersAsync(context, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>
    /// Makes the configured accounts recruiters. Only existing accounts are considered: granting the role at
    /// registration would hand it to whoever claims the address first.
    /// </summary>
    private async Task AssignRecruitersAsync(ApplicationDbContext context, CancellationToken cancellationToken)
    {
        var emails = access.Value.RecruiterEmails.Select(email => email.Trim().ToLowerInvariant()).ToList();
        var recruiters = await context.Users
            .Where(user => emails.Contains(user.Email) || user.Role == UserRole.Recruiter)
            .ToListAsync(cancellationToken);

        foreach (var user in recruiters)
        {
            user.AssignRole(emails.Contains(user.Email) ? UserRole.Recruiter : UserRole.Candidate);
        }
    }

    private static void CreateDirectoryFor(string connectionString)
    {
        if (Path.GetDirectoryName(new SqliteConnectionStringBuilder(connectionString).DataSource) is { Length: > 0 } directory)
        {
            Directory.CreateDirectory(directory);
        }
    }
}
