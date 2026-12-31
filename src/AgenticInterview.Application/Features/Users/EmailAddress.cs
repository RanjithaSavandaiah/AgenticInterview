namespace AgenticInterview.Application.Features.Users;

public static class EmailAddress
{
    public static string Normalize(string email) => email.Trim().ToLowerInvariant();
}
