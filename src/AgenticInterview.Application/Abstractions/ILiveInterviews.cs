using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.Application.Abstractions;

/// <summary>Read access to the in-memory state of interviews that are running right now.</summary>
public interface ILiveInterviews
{
    LiveInterviewSnapshot? Find(Guid sessionId);
}

public sealed record LiveInterviewSnapshot(
    IReadOnlyList<TranscriptEntry> Transcript,
    string? CandidateCode,
    string? RecruiterSummary);
