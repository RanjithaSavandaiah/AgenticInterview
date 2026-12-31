namespace AgenticInterview.Application.Abstractions;

public interface IPasswordHasher
{
    string Hash(string password);

    /// <summary>
    /// Verifies a password. A <c>null</c> hash takes as long as a real one and always fails, so response
    /// times do not reveal whether an account exists.
    /// </summary>
    bool Verify(string password, string? hash);
}
