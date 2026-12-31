using AgenticInterview.Application.Exceptions;
using AgenticInterview.Domain.Common;
using AgenticInterview.Domain.Interfaces;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AgenticInterview.Infrastructure.Persistence;

internal sealed class UnitOfWork(ApplicationDbContext context, IPublisher publisher) : IUnitOfWork
{
    private const int SqliteUniqueConstraint = 2067;

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var events = context.ChangeTracker.Entries<AggregateRoot>()
            .SelectMany(entry => entry.Entity.DequeueEvents())
            .ToList();

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("The data was changed by another request. Please try again.");
        }
        catch (DbUpdateException exception) when (IsDuplicate(exception.InnerException))
        {
            throw new ConflictException("This record already exists.");
        }

        // The data is committed, so its consequences have to follow even if the client has gone away.
        foreach (var domainEvent in events)
        {
            await publisher.Publish(domainEvent, CancellationToken.None);
        }
    }

    private static bool IsDuplicate(Exception? cause) => cause is
        SqliteException { SqliteExtendedErrorCode: SqliteUniqueConstraint } or
        PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
