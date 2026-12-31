namespace AgenticInterview.Domain.Interfaces;

public interface IUnitOfWork
{
    /// <summary>Persists pending changes, then publishes the domain events they raised.</summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
