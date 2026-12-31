using AgenticInterview.AgenticSystem.Guardrails;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.AgenticSystem.Blackboard;

/// <summary>What the agents know before the interview starts.</summary>
public sealed record InterviewBrief(
    Guid SessionId,
    Guid UserId,
    Guid CandidateId,
    string CandidateName,
    string ResumeText,
    string JobTitle,
    string JobDescription,
    InterviewConfiguration Configuration)
{
    /// <summary>What the candidate found difficult in earlier interviews.</summary>
    public IReadOnlyList<string> PracticeTopics { get; init; } = [];

    public string FirstName => CandidateName.Split(' ', 2)[0];

    public static InterviewBrief From(InterviewDetails details, IReadOnlyList<string> practiceTopics) => new(
        details.Session.Id,
        details.Session.UserId,
        details.Candidate.Id,
        details.Candidate.Name,
        ContactDetails.Remove(details.Candidate.ResumeText),
        details.Job.Title,
        details.Job.DescriptionText,
        details.Session.Configuration)
    {
        PracticeTopics = practiceTopics
    };
}
