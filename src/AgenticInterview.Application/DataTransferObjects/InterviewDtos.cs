using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.Application.DataTransferObjects;

/// <summary>An interview together with the candidate and role it belongs to.</summary>
public sealed record InterviewDetails(InterviewSession Session, CandidateProfile Candidate, JobDescriptionProfile Job);

public sealed record InterviewStatusDto(
    Guid SessionId,
    string CandidateName,
    string JobTitle,
    InterviewSessionStatus Status,
    int StrikeCount,
    InterviewConfiguration Configuration,
    DateTimeOffset? StartedAtUtc,
    DateTimeOffset? EndedAtUtc,
    string? TerminationReason,
    InterviewEvaluation? Evaluation,
    RecruiterView? RecruiterView);

/// <summary>Details that are only included when a recruiter asks.</summary>
public sealed record RecruiterView(string? CandidateCode, string? Summary);

public sealed record ActiveInterviewDto(
    Guid SessionId,
    string CandidateName,
    string JobTitle,
    InterviewSessionStatus Status,
    int StrikeCount,
    DateTimeOffset CreatedAtUtc);

/// <summary>One line in the history of a candidate.</summary>
public sealed record InterviewSummaryDto(
    Guid SessionId,
    string JobTitle,
    InterviewSessionStatus Status,
    InterviewFocus Focus,
    DateTimeOffset CreatedAtUtc,
    InterviewEvaluation? Evaluation)
{
    public DateTimeOffset DeletedAfterUtc => CreatedAtUtc.AddDays(InterviewSession.RetentionDays);
}

/// <summary>Detailed feedback for the candidate after an interview.</summary>
/// <param name="AgentNotes">What the agents in the background noticed. Empty after an exam.</param>
public sealed record InterviewDebriefDto(
    InterviewStatusDto Interview,
    IReadOnlyList<AnswerReview> Answers,
    IReadOnlyList<LearningPoint> LearningPoints,
    DeliveryStatistics Delivery,
    IReadOnlyList<TranscriptEntry> AgentNotes,
    DateTimeOffset DeletedAfterUtc);
