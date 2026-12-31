using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.Features.Interviews;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Interfaces;
using Microsoft.Extensions.Time.Testing;

namespace AgenticInterview.Application.Tests;

public sealed class StartInterviewTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IInterviewRepository> _interviews = new();
    private readonly Mock<IRepository<CandidateProfile>> _candidates = new();
    private readonly Mock<IRepository<JobDescriptionProfile>> _jobs = new();
    private readonly Mock<IDocumentTextExtractor> _documents = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly AppUser _user = TestData.User();

    public StartInterviewTests()
    {
        _users.Setup(users => users.GetByIdAsync(_user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_user);
        _documents
            .Setup(documents => documents.ExtractAsync(It.IsAny<DocumentUpload>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentUpload document, CancellationToken _) => $"text of {document.FileName}");
    }

    [Fact]
    public async Task Everything_is_created_in_one_transaction()
    {
        InterviewSession? session = null;
        CandidateProfile? candidate = null;
        JobDescriptionProfile? job = null;
        _interviews.Setup(interviews => interviews.Add(It.IsAny<InterviewSession>())).Callback<InterviewSession>(added => session = added);
        _candidates.Setup(candidates => candidates.Add(It.IsAny<CandidateProfile>())).Callback<CandidateProfile>(added => candidate = added);
        _jobs.Setup(jobs => jobs.Add(It.IsAny<JobDescriptionProfile>())).Callback<JobDescriptionProfile>(added => job = added);

        var id = await StartAsync(_user.Id);

        Assert.Equal(session!.Id, id);
        Assert.Equal(_user.Id, session.UserId);
        Assert.Equal(30, session.Configuration.DurationMinutes);
        Assert.Equal((candidate!.Id, job!.Id), (session.CandidateProfileId, session.JobDescriptionId));
        Assert.Equal(("Ada", "ada@example.com", "text of resume.txt"), (candidate.Name, candidate.Email, candidate.ResumeText));
        Assert.Equal(("Developer", "text of Developer.txt"), (job.Title, job.DescriptionText));
        Assert.Equal(1, _user.InterviewsUsedToday);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task The_daily_limit_is_enforced()
    {
        while (_user.TryUseInterview(TestData.Now))
        {
        }

        await Assert.ThrowsAsync<QuotaExceededException>(() => StartAsync(_user.Id));
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task An_unknown_user_cannot_start() =>
        await Assert.ThrowsAsync<NotFoundException>(() => StartAsync(Guid.NewGuid()));

    public static TheoryData<string, byte[], bool> Uploads => new()
    {
        { "a.txt", "text"u8.ToArray(), true },
        { "a.PDF", "%PDF-1.7"u8.ToArray(), true },
        { "a.docx", "PK\x03\x04rest"u8.ToArray(), true },
        { "a.pdf", "MZ executable"u8.ToArray(), false },
        { "a.doc", "anything"u8.ToArray(), false },
        { "a", "anything"u8.ToArray(), false },
        { "a.txt", [], false },
        { "a.txt", new byte[DocumentUpload.MaxSizeInBytes + 1], false }
    };

    [Theory]
    [MemberData(nameof(Uploads))]
    public void Uploads_are_checked_by_content_and_not_only_by_name(string name, byte[] content, bool isValid)
    {
        var command = new StartInterviewCommand(_user.Id, new DocumentUpload(name, content), TestData.TextFile(), new InterviewPreferences());

        Assert.Equal(isValid, new StartInterviewValidator().Validate(command).IsValid);
    }

    [Fact]
    public void Unknown_options_are_rejected()
    {
        var preferences = new InterviewPreferences(
            (InterviewFocus)99, (ExperienceLevel)99, (InterviewerStyle)99, (InterviewLength)99, (InterviewMode)99);

        Assert.Equal(5, new StartInterviewValidator()
            .Validate(new StartInterviewCommand(_user.Id, TestData.TextFile(), TestData.TextFile(), preferences)).Errors.Count);
    }

    [Fact]
    public async Task A_repeated_request_finds_the_first_interview()
    {
        var (requestId, existing) = (Guid.NewGuid(), Guid.NewGuid());
        _interviews.Setup(interviews => interviews.FindByRequestAsync(_user.Id, requestId, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        Assert.Equal(existing, await StartAsync(_user.Id, requestId));
        Assert.Equal(0, _user.InterviewsUsedToday);
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task The_slower_of_two_parallel_requests_gets_the_interview_of_the_faster_one()
    {
        var (requestId, winner) = (Guid.NewGuid(), Guid.NewGuid());
        _interviews
            .SetupSequence(interviews => interviews.FindByRequestAsync(_user.Id, requestId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid?)null)
            .ReturnsAsync(winner);
        _unitOfWork.Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new ConflictException("Duplicate"));

        Assert.Equal(winner, await StartAsync(_user.Id, requestId));
        await Assert.ThrowsAsync<ConflictException>(() => StartAsync(_user.Id));
    }

    private Task<Guid> StartAsync(Guid userId, Guid? requestId = null) =>
        new StartInterviewHandler(
            _users.Object, _interviews.Object, _candidates.Object, _jobs.Object, _documents.Object, _unitOfWork.Object,
            new FakeTimeProvider(TestData.Now))
        .Handle(new StartInterviewCommand(userId, TestData.TextFile(), TestData.TextFile("Developer.txt"), new InterviewPreferences(), requestId), default);
}
