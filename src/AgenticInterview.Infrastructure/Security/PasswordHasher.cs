namespace AgenticInterview.Infrastructure.Security;

/// <summary>
/// BCrypt-based password hashing service. 
/// Uses BCrypt.Net-Next — no external auth service required (zero cost).
/// </summary>
public static class PasswordHasher
{
    private const int WorkFactor = 12;

    /// <summary>
    /// Hashes a plaintext password using BCrypt with a random salt.
    /// </summary>
    public static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: WorkFactor);
    }

    /// <summary>
    /// Verifies a plaintext password against a BCrypt hash.
    /// </summary>
    public static bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
