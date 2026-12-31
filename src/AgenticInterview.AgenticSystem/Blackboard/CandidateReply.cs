namespace AgenticInterview.AgenticSystem.Blackboard;

public enum HelpRequest
{
    Hint,
    Clarification,
    Skip
}

/// <summary>What the candidate handed in for one turn: an answer, code, a request for help, or the wish to finish.</summary>
public sealed record CandidateReply(string? Answer = null, string? Code = null, bool EndsInterview = false, HelpRequest? Help = null)
{
    public static CandidateReply EndInterview { get; } = new(EndsInterview: true);

    /// <summary>True if the question is still open. Skipping it settles it as well.</summary>
    public bool KeepsQuestionOpen => Answer is null && Code is null && Help is HelpRequest.Hint or HelpRequest.Clarification;

    /// <summary>Folds replies that arrived while the interviewer was thinking into a single turn.</summary>
    public CandidateReply Merge(CandidateReply next) => new(
        Answer is null || next.Answer is null ? Answer ?? next.Answer : $"{Answer} {next.Answer}",
        next.Code ?? Code,
        EndsInterview || next.EndsInterview,
        next.Help ?? Help);
}
