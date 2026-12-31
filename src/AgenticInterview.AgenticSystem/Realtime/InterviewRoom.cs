using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Guardrails;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.AgenticSystem.Realtime;

/// <param name="Id">Chosen by the client. A reply that arrives twice with the same ID counts once.</param>
/// <param name="SpokenSeconds">How long the candidate spoke, or <c>null</c> when the answer was typed.</param>
public sealed record SpokenAnswer(Guid Id, string Text, int? SpokenSeconds = null);

/// <summary>What a candidate can do inside a running interview.</summary>
public interface IInterviewRoom
{
    bool IsParticipant(Guid sessionId, Guid userId);

    /// <summary>Tells the interviewer that the candidate is present, which starts the interview.</summary>
    void Join(Guid sessionId, Guid userId);

    Task AnswerAsync(Guid sessionId, Guid userId, SpokenAnswer answer, CancellationToken cancellationToken = default);

    Task SubmitCodeAsync(Guid sessionId, Guid userId, Guid replyId, string code, CancellationToken cancellationToken = default);

    Task AskForHelpAsync(Guid sessionId, Guid userId, Guid replyId, HelpRequest request, CancellationToken cancellationToken = default);

    void Finish(Guid sessionId, Guid userId);
}

public sealed class InterviewRoom(BlackboardStore blackboards, InterviewBroadcaster broadcaster) : IInterviewRoom
{
    private const int LongestPlausibleAnswerInSeconds = 15 * 60;

    public bool IsParticipant(Guid sessionId, Guid userId) => blackboards.Find(sessionId)?.Brief.UserId == userId;

    public void Join(Guid sessionId, Guid userId) => Enter(sessionId, userId).MarkCandidateJoined();

    public async Task AnswerAsync(Guid sessionId, Guid userId, SpokenAnswer answer, CancellationToken cancellationToken = default)
    {
        var blackboard = Enter(sessionId, userId);
        var input = CandidateInputGuard.Clean(answer.Text, CandidateInputGuard.MaxAnswerLength);
        if (input.Text.Length == 0 || !IsNew(blackboard, answer.Id))
        {
            return;
        }

        var spokenSeconds = answer.SpokenSeconds is > 0 and <= LongestPlausibleAnswerInSeconds ? answer.SpokenSeconds : null;
        await PostAsync(blackboard, input, input.Text, cancellationToken, spokenSeconds);
        Reply(blackboard, new CandidateReply(Answer: input.Text));
    }

    public async Task SubmitCodeAsync(
        Guid sessionId, Guid userId, Guid replyId, string code, CancellationToken cancellationToken = default)
    {
        var blackboard = Enter(sessionId, userId);
        var input = CandidateInputGuard.Clean(code, CandidateInputGuard.MaxCodeLength);
        if (input.Text.Length == 0 || !IsNew(blackboard, replyId))
        {
            return;
        }

        await broadcaster.UpdateCodeAsync(blackboard, input.Text, cancellationToken);
        await PostAsync(blackboard, input, $"I have submitted this code:\n{input.Text}", cancellationToken);
        Reply(blackboard, new CandidateReply(Code: input.Text));
    }

    public async Task AskForHelpAsync(
        Guid sessionId, Guid userId, Guid replyId, HelpRequest request, CancellationToken cancellationToken = default)
    {
        var blackboard = Enter(sessionId, userId);
        if (!IsNew(blackboard, replyId))
        {
            return;
        }

        var words = request switch
        {
            HelpRequest.Hint => "Could you give me a hint?",
            HelpRequest.Clarification => "Could you put the question in other words?",
            _ => "I'd like to skip this one."
        };
        await broadcaster.PostAsync(blackboard, TranscriptEntry.CandidateSpeaker, words, TranscriptAudience.Everyone, cancellationToken);
        Reply(blackboard, new CandidateReply(Help: request));
    }

    public void Finish(Guid sessionId, Guid userId) => Reply(Enter(sessionId, userId), CandidateReply.EndInterview);

    private InterviewBlackboard Enter(Guid sessionId, Guid userId) =>
        blackboards.Find(sessionId) is { } blackboard && blackboard.Brief.UserId == userId
            ? blackboard
            : throw new NotFoundException("This interview is not running.");

    private static bool IsNew(InterviewBlackboard blackboard, Guid replyId) => blackboard.Receive(replyId) switch
    {
        Reception.Accepted => true,
        Reception.Duplicate => false,
        _ => throw new ConflictException("Please wait for the interviewer before sending more.")
    };

    private async Task PostAsync(
        InterviewBlackboard blackboard,
        GuardedInput input,
        string content,
        CancellationToken cancellationToken,
        int? spokenSeconds = null)
    {
        await broadcaster.PostAsync(
            blackboard, TranscriptEntry.CandidateSpeaker, content, TranscriptAudience.Everyone, cancellationToken, spokenSeconds);
        if (input.IsSuspicious)
        {
            await broadcaster.PostAsync(
                blackboard, AgentCatalog.Proctor.Name, "The candidate tried to give instructions to the AI. The text was removed.",
                TranscriptAudience.Recruiters, cancellationToken);
        }
    }

    // Can only fail if several connections of the same candidate send at the same moment.
    private static void Reply(InterviewBlackboard blackboard, CandidateReply reply) => blackboard.TryReply(reply);
}
