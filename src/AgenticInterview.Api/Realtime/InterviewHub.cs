using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Hosting;
using AgenticInterview.AgenticSystem.Realtime;
using AgenticInterview.Api.Security;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.Features.Interviews;
using AgenticInterview.Application.Security;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AgenticInterview.Api.Realtime;

/// <summary>Messages the server sends to browsers.</summary>
public interface IInterviewClient
{
    Task MessagePosted(TranscriptEntry message);

    Task StatusChanged(InterviewSessionStatus status, string? reason);

    Task StrikeRecorded(int strikeCount, int strikeLimit);

    Task CodeUpdated(string code);

    Task SummaryUpdated(string summary);
}

[Authorize]
public sealed class InterviewHub(IInterviewRoom room, ScopedSender sender) : Hub<IInterviewClient>
{
    public const string Route = "/hubs/interview";

    private Requester Requester => Context.User!.ToRequester();

    /// <summary>The candidate enters the room, which starts the interview.</summary>
    public async Task Join(Guid sessionId)
    {
        if (!room.IsParticipant(sessionId, Requester.UserId))
        {
            throw new NotFoundException("This interview is not running.");
        }

        // Subscribe first, otherwise the greeting could be sent before this connection listens.
        await Groups.AddToGroupAsync(Context.ConnectionId, InterviewGroups.Candidate(sessionId));
        room.Join(sessionId, Requester.UserId);
    }

    /// <summary>A recruiter follows the interview without the candidate noticing.</summary>
    [Authorize(ApiSecurity.RecruiterPolicy)]
    public Task Observe(Guid sessionId) => Groups.AddToGroupAsync(Context.ConnectionId, InterviewGroups.Recruiters(sessionId));

    [Authorize(ApiSecurity.RecruiterPolicy)]
    public Task StopObserving(Guid sessionId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, InterviewGroups.Recruiters(sessionId));

    // Replies carry an ID, so the client can safely send them again when it is unsure whether they arrived.
    public Task Answer(Guid sessionId, SpokenAnswer answer) =>
        room.AnswerAsync(sessionId, Requester.UserId, answer, Context.ConnectionAborted);

    public Task SubmitCode(Guid sessionId, Guid replyId, string code) =>
        room.SubmitCodeAsync(sessionId, Requester.UserId, replyId, code, Context.ConnectionAborted);

    public Task AskForHelp(Guid sessionId, Guid replyId, HelpRequest request) =>
        room.AskForHelpAsync(sessionId, Requester.UserId, replyId, request, Context.ConnectionAborted);

    // Retried on conflicts: the interview is updated in the background, and a strike must not get lost.
    public Task ReportViolation(Guid sessionId, ProctoringViolationType type) =>
        sender.SendAsync(new ReportViolationCommand(sessionId, type, Requester), Context.ConnectionAborted);

    public void Finish(Guid sessionId) => room.Finish(sessionId, Requester.UserId);
}
