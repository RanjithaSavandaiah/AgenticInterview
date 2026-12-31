using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.Features.Interviews;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Interfaces;
using AgenticInterview.Domain.ValueObjects;
using Microsoft.Extensions.Time.Testing;

namespace AgenticInterview.Application.Tests;

public sealed class InterviewCommandTests
{
    private static readonly TranscriptEntry[] Transcript = [new("Candidate", "Hello", TestData.Now)];

    private static readonly AnswerReview Review = new(1, "Why?", "Because.", 50, "Say more.", null, "Because of the load.");
    private static readonly LearningPoint Topic = new(LearningPointKind.PracticeTopic, "Reasons");

    private readonly Mock<IInterviewRepository> _interviews = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly FakeTimeProvider _clock = new(TestData.Now);
    private readonly InterviewLifecycleHandler _lifecycle;

    public InterviewCommandTests() => _lifecycle = new(_interviews.Object, _unitOfWork.Object, _clock);

    [Fact]
    public async Task Beginning_starts_the_interview()
    {
        var session = Existing(started: false);

        await _lifecycle.Handle(new BeginInterviewCommand(session.Id), default);

        Assert.Equal(InterviewSessionStatus.InProgress, session.Status);
        VerifySaved();
    }

    [Fact]
    public async Task Completing_stores_result_and_transcript()
    {
        var session = Existing();
        var evaluation = new InterviewEvaluation(70, 70, "Hire");

        await _lifecycle.Handle(new CompleteInterviewCommand(session.Id, new InterviewDebrief(evaluation, [Review], [Topic]), Transcript), default);

        Assert.Equal(evaluation, session.Evaluation);
        Assert.Equal([Review], session.AnswerReviews);
        Assert.Equal([Topic], session.LearningPoints);
        Assert.Equal(Transcript, session.Transcript);
        VerifySaved();
    }

    [Fact]
    public async Task Aborting_keeps_the_original_reason_but_still_stores_the_transcript()
    {
        var session = Existing();
        session.Terminate("Recruiter decision", TestData.Now);

        await _lifecycle.Handle(new AbortInterviewCommand(session.Id, "Interrupted", Transcript), default);

        Assert.Equal("Recruiter decision", session.TerminationReason);
        Assert.Equal(Transcript, session.Transcript);
        VerifySaved();
    }

    [Fact]
    public async Task Explanations_are_attached_to_incidents()
    {
        var session = Existing();
        session.RecordIncident(ProctoringViolationType.Paste, TestData.Now);

        await _lifecycle.Handle(new ExplainIncidentsCommand(session.Id, [session.Incidents.Single().Id], "Pasted code."), default);

        Assert.Equal("Pasted code.", session.Incidents.Single().Analysis);
        VerifySaved();
    }

    [Fact]
    public async Task Stale_interviews_are_terminated()
    {
        var session = TestData.Interview().Session;
        _interviews
            .Setup(interviews => interviews.ListStaleAsync(TestData.Now.AddHours(-3), It.IsAny<CancellationToken>()))
            .ReturnsAsync([session]);

        Assert.Equal(1, await _lifecycle.Handle(new CloseStaleInterviewsCommand(TimeSpan.FromHours(3)), default));

        Assert.Equal(InterviewSessionStatus.Terminated, session.Status);
        VerifySaved();
    }

    [Fact]
    public async Task Expired_interviews_are_deleted_in_batches()
    {
        var first = TestData.Interview().Session;
        var second = TestData.Interview().Session;
        _interviews
            .SetupSequence(interviews => interviews.ListCreatedBeforeAsync(TestData.Now.AddDays(-30), 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync([first])
            .ReturnsAsync([second])
            .ReturnsAsync([]);

        Assert.Equal(2, await _lifecycle.Handle(new DeleteExpiredInterviewsCommand(), default));

        _interviews.Verify(interviews => interviews.RemoveAsync(new[] { second }, It.IsAny<CancellationToken>()));
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Only_finished_interviews_can_be_deleted()
    {
        var session = Existing();
        var handler = new DeleteInterviewHandler(_interviews.Object, _unitOfWork.Object);
        var command = new DeleteInterviewCommand(session.Id, TestData.Recruiter);
        await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(command, default));

        session.Complete(null, TestData.Now);
        await handler.Handle(command, default);

        _interviews.Verify(interviews => interviews.RemoveAsync(new[] { session }, It.IsAny<CancellationToken>()));
        VerifySaved();
    }

    [Fact]
    public async Task A_violation_becomes_a_strike()
    {
        var session = Existing();
        var handler = new ReportViolationHandler(_interviews.Object, _unitOfWork.Object, _clock);

        await handler.Handle(new ReportViolationCommand(session.Id, ProctoringViolationType.TabSwitch, TestData.Recruiter), default);

        Assert.Equal(ProctoringViolationType.TabSwitch, Assert.Single(session.Incidents).Type);
        VerifySaved();
    }

    [Fact]
    public async Task A_recruiter_can_terminate()
    {
        var session = Existing();
        var handler = new TerminateInterviewHandler(_interviews.Object, _unitOfWork.Object, _clock);

        await handler.Handle(new TerminateInterviewCommand(session.Id, "No-show", TestData.Recruiter), default);

        Assert.Equal("No-show", session.TerminationReason);
        VerifySaved();
    }

    [Fact]
    public async Task Unknown_interviews_are_reported() =>
        await Assert.ThrowsAsync<NotFoundException>(() => _lifecycle.Handle(new BeginInterviewCommand(Guid.NewGuid()), default));

    [Fact]
    public void Commands_are_validated()
    {
        Assert.False(new ReportViolationValidator()
            .Validate(new ReportViolationCommand(Guid.NewGuid(), (ProctoringViolationType)99, TestData.Recruiter)).IsValid);
        Assert.False(new TerminateInterviewValidator()
            .Validate(new TerminateInterviewCommand(Guid.NewGuid(), "", TestData.Recruiter)).IsValid);
    }

    private InterviewSession Existing(bool started = true)
    {
        var session = TestData.Interview(started: started).Session;
        _interviews.Setup(interviews => interviews.GetByIdAsync(session.Id, It.IsAny<CancellationToken>())).ReturnsAsync(session);
        return session;
    }

    private void VerifySaved() =>
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
}
