using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Enums;

namespace AgenticInterview.AgenticSystem.Realtime;

/// <summary>Writes to the blackboard and tells connected clients about it, in that order.</summary>
public sealed class InterviewBroadcaster(IConversationNotifier notifier)
{
    public Task PostAsync(
        InterviewBlackboard blackboard,
        string speaker,
        string content,
        TranscriptAudience audience,
        CancellationToken cancellationToken,
        int? spokenSeconds = null)
    {
        var entry = blackboard.Post(speaker, content, audience, spokenSeconds);
        return notifier.MessagePostedAsync(blackboard.SessionId, entry, cancellationToken);
    }

    public Task UpdateSummaryAsync(InterviewBlackboard blackboard, string summary, CancellationToken cancellationToken)
    {
        blackboard.SetRecruiterSummary(summary);
        return notifier.SummaryUpdatedAsync(blackboard.SessionId, summary, cancellationToken);
    }

    public Task UpdateCodeAsync(InterviewBlackboard blackboard, string code, CancellationToken cancellationToken)
    {
        blackboard.SetCandidateCode(code);
        return notifier.CodeUpdatedAsync(blackboard.SessionId, code, cancellationToken);
    }
}
