using AgenticInterview.Application.Abstractions;

namespace AgenticInterview.Infrastructure.Security;

internal sealed class BCryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    private static readonly string DecoyHash = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString(), WorkFactor);

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string? hash) => BCrypt.Net.BCrypt.Verify(password, hash ?? DecoyHash) && hash is not null;
}
