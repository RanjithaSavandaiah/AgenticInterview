using AgenticInterview.Domain.Interfaces;

namespace AgenticInterview.Domain.Common;

public abstract class AggregateRoot : BaseEntity
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public DateTimeOffset CreatedAtUtc { get; protected init; }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;

    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public IReadOnlyList<IDomainEvent> DequeueEvents()
    {
        IDomainEvent[] pending = [.. _domainEvents];
        _domainEvents.Clear();
        return pending;
    }
}
