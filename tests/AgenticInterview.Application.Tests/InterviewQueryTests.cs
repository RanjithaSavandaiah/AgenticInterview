using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.Features.Interviews;
using AgenticInterview.Application.Security;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.Application.Tests;

public sealed class InterviewQueryTests
{
    private static readonly TranscriptEntry Spoken = new("Candidate", "Hello", TestData.Now);
    private static readonly TranscriptEntry Note = new("Fact Checker", "Wrong", TestData.Now, TranscriptAudience.Recruiters);

    private readonly Mock<IInterviewRepository> _interviews = new();
    private readonly Mock<ILiveInterviews> _live = new();
    private readonly Mock<IReportRenderer> _reports = new();
    private readonly InterviewDetails _details = TestData.Interview();
    private readonly InterviewQueryHandler _handler;

    public InterviewQueryTests()
    {
        _interviews.Setup(interviews => interviews.FindDetailsAsync(_details.Session.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_details);
        _handler = new InterviewQueryHandler(_interviews.Object, _live.Object, _reports.Object);
    }

    private Requester Candidate => new(_details.Session.UserId, UserRole.Candidate);

    [Fact]
    public async Task Candidates_do_not_see_the_recruiter_view()
    {
        var status = await _handler.Handle(new GetInterviewStatusQuery(_details.Session.Id, Candidate), default);

        Assert.Equal(("Ada", "Developer", InterviewSessionStatus.InProgress), (status.CandidateName, status.JobTitle, status.Status));
        Assert.Equal((0, new InterviewConfiguration(30, 3)), (status.StrikeCount, status.Configuration));
        Assert.Null(status.RecruiterView);
    }

    [Fact]
    public async Task Recruiters_see_live_code_and_summary()
    {
        _live.Setup(live => live.Find(_details.Session.Id)).Returns(new LiveInterviewSnapshot([], "code", "summary"));

        var status = await _handler.Handle(new GetInterviewStatusQuery(_details.Session.Id, TestData.Recruiter), default);

        Assert.Equal(new RecruiterView("code", "summary"), status.RecruiterView);
    }

    [Fact]
    public async Task Recruiters_get_an_empty_view_when_the_interview_is_not_live()
    {
        var status = await _handler.Handle(new GetInterviewStatusQuery(_details.Session.Id, TestData.Recruiter), default);

        Assert.Equal(new RecruiterView(null, null), status.RecruiterView);
    }

    [Fact]
    public async Task Live_messages_are_filtered_by_audience()
    {
        _live.Setup(live => live.Find(_details.Session.Id)).Returns(new LiveInterviewSnapshot([Spoken, Note], null, null));

        Assert.Equal([Spoken], await _handler.Handle(new GetInterviewMessagesQuery(_details.Session.Id, Candidate), default));
        Assert.Equal([Spoken, Note], await _handler.Handle(new GetInterviewMessagesQuery(_details.Session.Id, TestData.Recruiter), default));
    }

    [Fact]
    public async Task Archived_messages_are_used_after_the_interview()
    {
        _details.Session.ArchiveTranscript([Spoken, Note]);

        Assert.Equal([Spoken], await _handler.Handle(new GetInterviewMessagesQuery(_details.Session.Id, Candidate), default));
    }

    [Fact]
    public async Task The_report_exists_only_after_the_end()
    {
        var query = new GetInterviewReportQuery(_details.Session.Id, Candidate);
        await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(query, default));

        _details.Session.Complete(null, TestData.Now);
        _reports.Setup(reports => reports.Render(_details)).Returns([1, 2, 3]);

        Assert.Equal([1, 2, 3], await _handler.Handle(query, default));
    }

    [Theory]
    [InlineData(InterviewMode.Practice, true)]
    [InlineData(InterviewMode.Exam, false)]
    public async Task Feedback_includes_the_notes_of_the_agents_only_after_practice(InterviewMode mode, bool showsNotes)
    {
        var details = TestData.Interview(mode: mode);
        var query = new GetInterviewDebriefQuery(details.Session.Id, new Requester(details.Session.UserId, UserRole.Candidate));
        _interviews.Setup(interviews => interviews.FindDetailsAsync(details.Session.Id, It.IsAny<CancellationToken>())).ReturnsAsync(details);
        await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(query, default));

        AnswerReview[] reviews = [new(2, "Q", "A", 50, "F", null, "S"), new(1, "Q", "A", 50, "F", null, "S")];
        LearningPoint point = new(LearningPointKind.Strength, "Clear");
        details.Session.ArchiveTranscript([Spoken, Note]);
        details.Session.Complete(new InterviewDebrief(new InterviewEvaluation(70, 70, "Hire"), reviews, [point]), TestData.Now);

        var debrief = await _handler.Handle(query, default);

        Assert.Equal(70, debrief.Interview.Evaluation!.CompositeScore);
        Assert.Equal([1, 2], debrief.Answers.Select(review => review.Number));
        Assert.Equal([point], debrief.LearningPoints);
        Assert.Equal(1, debrief.Delivery.Answers);
        Assert.Equal(showsNotes ? [Note] : [], debrief.AgentNotes);
        Assert.Equal(TestData.Now.AddDays(30), debrief.DeletedAfterUtc);
    }

    [Fact]
    public async Task The_history_belongs_to_the_user()
    {
        InterviewSummaryDto[] history = [new(Guid.NewGuid(), "Developer", InterviewSessionStatus.Completed, InterviewFocus.Mixed, TestData.Now, null)];
        _interviews
            .Setup(interviews => interviews.ListRecentAsync(Candidate.UserId, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(history);

        Assert.Equal(history, await _handler.Handle(new GetMyInterviewsQuery(Candidate.UserId), default));
        Assert.Equal(TestData.Now.AddDays(30), history[0].DeletedAfterUtc);
    }

    [Fact]
    public async Task Unknown_interviews_are_reported() =>
        await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(new GetInterviewStatusQuery(Guid.NewGuid(), Candidate), default));

    [Fact]
    public async Task Active_interviews_come_from_the_repository()
    {
        ActiveInterviewDto[] active = [new(_details.Session.Id, "Ada", "Developer", InterviewSessionStatus.InProgress, 0, TestData.Now)];
        _interviews.Setup(interviews => interviews.ListActiveAsync(It.IsAny<CancellationToken>())).ReturnsAsync(active);

        Assert.Equal(active, await _handler.Handle(new GetActiveInterviewsQuery(TestData.Recruiter), default));
    }
}
