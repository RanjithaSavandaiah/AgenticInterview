using AgenticInterview.Domain.Enums;

namespace AgenticInterview.Domain.ValueObjects;

/// <param name="SpokenSeconds">How long the candidate spoke, or <c>null</c> when the answer was typed.</param>
public sealed record TranscriptEntry(
    string Speaker,
    string Content,
    DateTimeOffset OccurredAtUtc,
    TranscriptAudience Audience = TranscriptAudience.Everyone,
    int? SpokenSeconds = null)
{
    public const string CandidateSpeaker = "Candidate";

    public bool IsFromCandidate => Speaker == CandidateSpeaker;
}
