using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Hosting;
using AgenticInterview.AgenticSystem.Realtime;
using AgenticInterview.AgenticSystem.Telemetry;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Events;
using MediatR;

namespace AgenticInterview.AgenticSystem.EventHandlers;

internal sealed class InterviewCreatedHandler(IInterviewRepository interviews, InterviewHost host, TimeProvider clock)
    : INotificationHandler<InterviewCreatedEvent>
{
    private const int MaxPracticeTopics = 3;

    public async Task Handle(InterviewCreatedEvent notification, CancellationToken cancellationToken)
    {
        var details = await interviews.FindDetailsAsync(notification.SessionId, cancellationToken)
            ?? throw new NotFoundException("Interview not found.");
        var practiceTopics = await interviews.ListPracticeTopicsAsync(details.Session.UserId, MaxPracticeTopics, cancellationToken);
        host.Enqueue(new InterviewBlackboard(InterviewBrief.From(details, practiceTopics), clock));
    }
}

internal sealed class InterviewStatusHandler(BlackboardStore blackboards, IInterviewNotifier notifier) :
    INotificationHandler<InterviewStartedEvent>,
    INotificationHandler<InterviewCompletedEvent>,
    INotificationHandler<InterviewTerminatedEvent>
{
    public Task Handle(InterviewStartedEvent notification, CancellationToken cancellationToken)
    {
        InterviewTelemetry.InterviewsStarted.Add(1);
        return notifier.StatusChangedAsync(notification.SessionId, InterviewSessionStatus.InProgress, null, cancellationToken);
    }

    public Task Handle(InterviewCompletedEvent notification, CancellationToken cancellationToken) =>
        EndAsync(notification.SessionId, InterviewSessionStatus.Completed, null, cancellationToken);

    public Task Handle(InterviewTerminatedEvent notification, CancellationToken cancellationToken)
    {
        blackboards.Find(notification.SessionId)?.Stop();
        return EndAsync(notification.SessionId, InterviewSessionStatus.Terminated, notification.Reason, cancellationToken);
    }

    private Task EndAsync(Guid sessionId, InterviewSessionStatus status, string? reason, CancellationToken cancellationToken)
    {
        InterviewTelemetry.InterviewsEnded.Add(1, new KeyValuePair<string, object?>("status", status.ToString()));
        return notifier.StatusChangedAsync(sessionId, status, reason, cancellationToken);
    }
}

internal sealed class ProctoringIncidentHandler(
    BlackboardStore blackboards, InterviewBroadcaster broadcaster, IInterviewNotifier notifier)
    : INotificationHandler<ProctoringIncidentRecordedEvent>
{
    public async Task Handle(ProctoringIncidentRecordedEvent notification, CancellationToken cancellationToken)
    {
        InterviewTelemetry.ProctoringViolations.Add(1, new KeyValuePair<string, object?>("type", notification.Type.ToString()));
        await notifier.StrikeRecordedAsync(notification.SessionId, notification.StrikeCount, notification.StrikeLimit, cancellationToken);

        if (blackboards.Find(notification.SessionId) is { } blackboard && notification.StrikeCount < notification.StrikeLimit)
        {
            blackboard.AddIncident(new PendingIncident(notification.IncidentId, notification.Type));
            await broadcaster.PostAsync(
                blackboard,
                AgentCatalog.Proctor.Name,
                $"Warning {notification.StrikeCount} of {notification.StrikeLimit}: please stay focused on the interview window.",
                TranscriptAudience.Everyone,
                cancellationToken);
        }
    }
}
