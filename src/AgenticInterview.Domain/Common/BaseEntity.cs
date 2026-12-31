namespace AgenticInterview.Domain.Common;

public abstract class BaseEntity
{
    // Version 7 GUIDs are time-ordered, which keeps the primary key index append-only.
    public Guid Id { get; private init; } = Guid.CreateVersion7();
}
