using AgenticInterview.Domain.Common;

namespace AgenticInterview.Domain.Interfaces;

public interface IRepository<T> where T : AggregateRoot
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    void Add(T aggregate);
}
