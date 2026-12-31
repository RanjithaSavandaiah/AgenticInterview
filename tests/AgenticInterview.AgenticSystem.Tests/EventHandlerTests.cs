using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.EventHandlers;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Events;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.AgenticSystem.Tests;

public sealed class EventHandlerTests : IDisposable
{
    private readonly InterviewWorld _world = new();
    private readonly InterviewBlackboard _blackboard;

    public EventHandlerTests()
    {
        _blackboard = _world.NewBlackboard();
        _world.Blackboards.Add(_blackboard);
    }

    [Fact]
    public async Task A_new_interview_is_handed_to_the_host_with_its_brief()
    {
        var now = _world.Clock.GetUtcNow();
        var candidate = new CandidateProfile("Ada", "ada@example.com", "Resume", now);
        var job = new JobDescriptionProfile("Developer", "Job", now);
        var session = new InterviewSession(Guid.NewGuid(), candidate.Id, job.Id, new InterviewConfiguration(30, 3), now);
        var interviews = new Mock<IInterviewRepository>();
        interviews
            .Setup(repository => repository.FindDetailsAsync(session.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new InterviewDetails(session, candidate, job));
        interviews
            .Setup(repository => repository.ListPracticeTopicsAsync(session.UserId, 3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(["Kafka"]);
        var handler = new InterviewCreatedHandler(interviews.Object, _world.Host, _world.Clock);

        await handler.Handle(new InterviewCreatedEvent(session.Id), default);

        var brief = _world.Blackboards.Find(session.Id)!.Brief;
        Assert.Equal(["Kafka"], brief.PracticeTopics);
        Assert.Equal(
            new InterviewBrief(session.Id, session.UserId, candidate.Id, "Ada", "Resume", "Developer", "Job", session.Configuration)
            {
                PracticeTopics = brief.PracticeTopics
            },
            brief);
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(new InterviewCreatedEvent(Guid.NewGuid()), default));
    }

    [Fact]
    public async Task Status_changes_are_announced()
    {
        var handler = new InterviewStatusHandler(_world.Blackboards, _world.Notifier.Object);

        await handler.Handle(new InterviewStartedEvent(_blackboard.SessionId), default);
        await handler.Handle(new InterviewCompletedEvent(_blackboard.SessionId), default);
        Assert.False(_blackboard.Stopping.IsCancellationRequested);

        await handler.Handle(new InterviewTerminatedEvent(_blackboard.SessionId, "Reason"), default);
        await handler.Handle(new InterviewTerminatedEvent(Guid.NewGuid(), "Not running here"), default);

        Assert.True(_blackboard.Stopping.IsCancellationRequested);
        VerifyStatus(InterviewSessionStatus.InProgress, null);
        VerifyStatus(InterviewSessionStatus.Completed, null);
        VerifyStatus(InterviewSessionStatus.Terminated, "Reason");
    }

    [Fact]
    public async Task A_strike_warns_the_candidate_and_is_queued_for_analysis()
    {
        var incident = new ProctoringIncidentRecordedEvent(_blackboard.SessionId, Guid.NewGuid(), ProctoringViolationType.Paste, 1, 3);

        await HandleAsync(incident);

        Assert.StartsWith("Warning 1 of 3", Assert.Single(_blackboard.Snapshot().Transcript).Content);
        Assert.Equal([new PendingIncident(incident.IncidentId, ProctoringViolationType.Paste)], _blackboard.TakeIncidents());
        _world.Notifier.Verify(notifier => notifier.StrikeRecordedAsync(_blackboard.SessionId, 1, 3, It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task There_is_no_warning_after_the_last_strike_or_for_unknown_interviews()
    {
        await HandleAsync(new ProctoringIncidentRecordedEvent(_blackboard.SessionId, Guid.NewGuid(), ProctoringViolationType.Paste, 3, 3));
        await HandleAsync(new ProctoringIncidentRecordedEvent(Guid.NewGuid(), Guid.NewGuid(), ProctoringViolationType.Paste, 1, 3));

        Assert.Empty(_blackboard.Snapshot().Transcript);
    }

    public void Dispose() => _world.Dispose();

    private Task HandleAsync(ProctoringIncidentRecordedEvent incident) =>
        new ProctoringIncidentHandler(_world.Blackboards, _world.Broadcaster, _world.Notifier.Object).Handle(incident, default);

    private void VerifyStatus(InterviewSessionStatus status, string? reason) => _world.Notifier.Verify(
        notifier => notifier.StatusChangedAsync(_blackboard.SessionId, status, reason, It.IsAny<CancellationToken>()), Times.Once);
}
