using System.ComponentModel.DataAnnotations;

namespace AgenticInterview.AgenticSystem;

public sealed class InterviewOptions
{
    public const string SectionName = "Interview";

    [Range(1, 20)]
    public int TechnicalQuestions { get; init; } = 5;

    [Range(1, 20)]
    public int BehavioralQuestions { get; init; } = 3;

    /// <summary>Interviews that may run at the same time on this instance; later ones wait for a free slot.</summary>
    [Range(1, 10_000)]
    public int MaxConcurrentInterviews { get; init; } = 100;

    /// <summary>How long a created interview waits for the candidate to enter the room.</summary>
    public TimeSpan JoinTimeout { get; init; } = TimeSpan.FromMinutes(15);

    /// <summary>Older transcript messages are compacted once an agent's prompt reaches this size.</summary>
    [Range(8_000, 1_000_000)]
    public int MaxContextTokens { get; init; } = 32_000;
}
