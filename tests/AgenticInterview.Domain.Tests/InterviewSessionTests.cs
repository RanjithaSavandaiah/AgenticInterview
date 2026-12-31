using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Events;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.Domain.Tests;

public sealed class InterviewSessionTests
{
    private static readonly DateTimeOffset Now = new(2026, 3, 10, 9, 0, 0, TimeSpan.Zero);

    private readonly InterviewSession _session =
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new InterviewConfiguration(30, StrikeLimit: 3), Now);

    [Fact]
    public void Creating_an_interview_announces_it()
    {
        Assert.Equal(InterviewSessionStatus.NotStarted, _session.Status);
        Assert.Equal(new InterviewCreatedEvent(_session.Id), Assert.Single(_session.DomainEvents));
        Assert.Equal(TimeSpan.FromMinutes(30), _session.Configuration.Duration);
    }

    [Fact]
    public void Events_are_handed_out_once()
    {
        Assert.Single(_session.DequeueEvents());
        Assert.Empty(_session.DequeueEvents());
    }

    [Fact]
    public void Starting_records_the_time_and_works_once()
    {
        _session.Start(Now.AddMinutes(1));

        Assert.Equal(InterviewSessionStatus.InProgress, _session.Status);
        Assert.Equal(Now.AddMinutes(1), _session.StartedAtUtc);
        Assert.Contains(new InterviewStartedEvent(_session.Id), _session.DomainEvents);
        Assert.Throws<InvalidOperationException>(() => _session.Start(Now));
    }

    [Fact]
    public void The_last_allowed_strike_terminates_the_interview()
    {
        _session.Start(Now);

        _session.RecordIncident(ProctoringViolationType.TabSwitch, Now);
        _session.RecordIncident(ProctoringViolationType.Paste, Now);
        Assert.False(_session.HasEnded);

        _session.RecordIncident(ProctoringViolationType.WindowBlur, Now);

        Assert.Equal(InterviewSessionStatus.Terminated, _session.Status);
        Assert.Equal("Maximum proctoring strikes exceeded.", _session.TerminationReason);
        Assert.Equal([1, 2, 3], _session.DomainEvents.OfType<ProctoringIncidentRecordedEvent>().Select(incident => incident.StrikeCount));
        Assert.Single(_session.DomainEvents.OfType<InterviewTerminatedEvent>());
    }

    [Fact]
    public void Incidents_outside_a_running_interview_are_ignored()
    {
        _session.RecordIncident(ProctoringViolationType.TabSwitch, Now);
        _session.Terminate("Cancelled", Now);
        _session.RecordIncident(ProctoringViolationType.TabSwitch, Now);

        Assert.Empty(_session.Incidents);
    }

    [Fact]
    public void Only_the_given_incidents_are_explained()
    {
        _session.Start(Now);
        _session.RecordIncident(ProctoringViolationType.TabSwitch, Now);
        _session.RecordIncident(ProctoringViolationType.Copy, Now.AddMinutes(1));

        _session.ExplainIncidents([_session.Incidents.First().Id], "Looked something up.");

        Assert.Collection(
            _session.Incidents,
            first => Assert.Equal("Looked something up.", first.Analysis),
            second =>
            {
                Assert.Null(second.Analysis);
                Assert.Equal(ProctoringViolationType.Copy, second.Type);
                Assert.Equal(Now.AddMinutes(1), second.OccurredAtUtc);
            });
    }

    [Fact]
    public void Completing_stores_the_evaluation()
    {
        var evaluation = new InterviewEvaluation(80, 60, "Solid.");
        _session.Start(Now);

        _session.Complete(new InterviewDebrief(evaluation, [], []), Now.AddMinutes(20));

        Assert.True(_session.HasEnded);
        Assert.Equal(evaluation, _session.Evaluation);
        Assert.Equal(Now.AddMinutes(20), _session.EndedAtUtc);
        Assert.Contains(new InterviewCompletedEvent(_session.Id), _session.DomainEvents);
    }

    [Fact]
    public void An_interview_that_is_not_running_cannot_be_completed() =>
        Assert.Throws<InvalidOperationException>(() => _session.Complete(null, Now));

    [Fact]
    public void The_first_termination_reason_wins()
    {
        _session.Terminate("First", Now);
        _session.Terminate("Second", Now.AddMinutes(1));

        Assert.Equal("First", _session.TerminationReason);
        Assert.Equal(Now, _session.EndedAtUtc);
    }

    [Fact]
    public void Archiving_replaces_the_transcript()
    {
        _session.ArchiveTranscript([new TranscriptEntry("Candidate", "Old", Now)]);
        _session.ArchiveTranscript([new TranscriptEntry("Candidate", "New", Now)]);

        Assert.Equal("New", Assert.Single(_session.Transcript).Content);
    }

    [Fact]
    public void Every_change_raises_the_version()
    {
        _session.Start(Now);
        _session.RecordIncident(ProctoringViolationType.TabSwitch, Now);
        _session.Complete(null, Now);

        Assert.Equal(3, _session.Version);
    }

    [Fact]
    public void Practice_is_not_proctored()
    {
        var practice = new InterviewSession(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new InterviewConfiguration(30, 3, Mode: InterviewMode.Practice), Now);
        practice.Start(Now);

        practice.RecordIncident(ProctoringViolationType.TabSwitch, Now);

        Assert.Empty(practice.Incidents);
        Assert.Equal(Now.AddDays(30), practice.DeletedAfterUtc);
    }
}
