using System;
using System.Threading;
using System.Threading.Tasks;
using AgenticInterview.Application.Features.Interviews.Commands;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Interfaces;
using AgenticInterview.Domain.ValueObjects;
using Moq;
using Xunit;

namespace AgenticInterview.Application.Tests.Features.Interviews;

public class InterviewCommandHandlersTests
{
    private readonly Mock<IRepository<InterviewSession>> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;

    public InterviewCommandHandlersTests()
    {
        _repositoryMock = new Mock<IRepository<InterviewSession>>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
    }

    [Fact]
    public async Task ReportProctoringIncident_ValidSession_RecordsIncidentAndSaves()
    {
        var sessionId = Guid.NewGuid();
        var config = new InterviewConfiguration(60, [InterviewQuestionType.Theory], QuestionDifficultyLevel.Medium, true, 3);
        var session = new InterviewSession(Guid.NewGuid(), Guid.NewGuid(), config);
        session.StartSession();

        _repositoryMock.Setup(repository => repository.GetByIdAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        var handler = new ReportProctoringIncidentCommandHandler(_repositoryMock.Object, _unitOfWorkMock.Object);
        var command = new ReportProctoringIncidentCommand(sessionId, ProctoringViolationType.TabSwitch, "Candidate opened another tab", true);

        await handler.Handle(command, CancellationToken.None);

        Assert.Single(session.Incidents);
        _repositoryMock.Verify(repository => repository.UpdateAsync(session, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReportProctoringIncident_InvalidSession_ThrowsArgumentException()
    {
        var sessionId = Guid.NewGuid();
        _repositoryMock.Setup(repository => repository.GetByIdAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((InterviewSession?)null);

        var handler = new ReportProctoringIncidentCommandHandler(_repositoryMock.Object, _unitOfWorkMock.Object);
        var command = new ReportProctoringIncidentCommand(sessionId, ProctoringViolationType.WindowBlur, "Blur", true);

        await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task SubmitInterviewScore_ValidSession_CompletesSessionAndSaves()
    {
        var sessionId = Guid.NewGuid();
        var config = new InterviewConfiguration(60, [InterviewQuestionType.Theory], QuestionDifficultyLevel.Medium, true, 3);
        var session = new InterviewSession(Guid.NewGuid(), Guid.NewGuid(), config);
        session.StartSession();

        _repositoryMock.Setup(repository => repository.GetByIdAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        var handler = new SubmitInterviewScoreCommandHandler(_repositoryMock.Object, _unitOfWorkMock.Object);
        var command = new SubmitInterviewScoreCommand(sessionId, 90, "Strong Hire");

        await handler.Handle(command, CancellationToken.None);

        Assert.Equal(InterviewSessionStatus.Completed, session.Status);
        Assert.Equal(90, session.FinalScore?.Value);
        Assert.Equal("Strong Hire", session.Recommendation);
        _repositoryMock.Verify(repository => repository.UpdateAsync(session, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
