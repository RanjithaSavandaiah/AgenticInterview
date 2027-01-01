using System.ComponentModel.DataAnnotations;
using AgenticInterview.Infrastructure.Persistence;

namespace AgenticInterview.Infrastructure.Options;

public enum DatabaseProvider
{
    Sqlite,
    Postgres
}

public sealed class DatabaseOptions : IValidatableObject
{
    public const string SectionName = "Database";
    public const string ConnectionStringsSection = "ConnectionStrings";

    public DatabaseProvider Provider { get; init; }

    [Required]
    public string DefaultConnection { get; init; } = string.Empty;

    /// <summary>Always SQLite. Holds embeddings only while an interview runs, so it does not need durable storage.</summary>
    [Required]
    public string VectorDbConnection { get; init; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Provider == DatabaseProvider.Postgres && PostgresConnectionString.Normalize(DefaultConnection) is null)
        {
            yield return new ValidationResult(
                $"{ConnectionStringsSection}__{nameof(DefaultConnection)} is missing or not a PostgreSQL connection. Set it to "
                + "\"postgresql://user:password@host/database\" or \"Host=...;Database=...;Username=...;Password=...\".",
                [nameof(DefaultConnection)]);
        }
    }
}

public sealed class AccessOptions
{
    public const string SectionName = "Access";

    /// <summary>Existing accounts that may observe and terminate interviews. Applied at startup.</summary>
    public string[] RecruiterEmails { get; init; } = [];
}

public enum AiMode
{
    Online,

    /// <summary>Canned answers for local development and automated tests. Needs no API keys.</summary>
    Offline
}

public sealed class AiOptions : IValidatableObject
{
    public const string SectionName = "AI";

    public AiMode Mode { get; init; }

    public string GeminiApiKey { get; init; } = string.Empty;

    [Required]
    public string GeminiModel { get; init; } = "gemini-2.5-flash";

    /// <summary>Optional. Without it there is no fallback when Gemini is unavailable.</summary>
    public string GroqApiKey { get; init; } = string.Empty;

    [Required]
    public string GroqModel { get; init; } = "openai/gpt-oss-120b";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Mode == AiMode.Online && string.IsNullOrWhiteSpace(GeminiApiKey))
        {
            yield return new ValidationResult(
                $"Set {SectionName}:{nameof(GeminiApiKey)}, or {SectionName}:{nameof(Mode)} to {AiMode.Offline} for development without a key.",
                [nameof(GeminiApiKey)]);
        }
    }
}
