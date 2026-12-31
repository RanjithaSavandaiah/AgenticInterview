using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Interfaces;

namespace AgenticInterview.Application.Abstractions;

public interface IUserRepository : IRepository<AppUser>
{
    Task<AppUser?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    void Remove(AppUser user);
}
