using System;
using System.Collections.Generic;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using Xunit;

namespace AgenticInterview.Domain.Tests.Entities;

public class InterviewSessionExtendedTests
{
    private readonly InterviewConfiguration _defaultConfig = new(
        DurationMinutes: 30,
        AllowedQuestionTypes: [InterviewQuestionType.Theory, InterviewQuestionType.Coding],
        StartingDifficulty: QuestionDifficultyLevel.Medium,
        IsProctoringStrict: true,
        StrikeLimit: 3
    );

    [Fact]
    public void StartSession_WhenAlreadyStarted_ThrowsInvalidOperationException()
    {
        var session = new InterviewSession(Guid.NewGuid(), Guid.NewGuid(), _defaultConfig);
        session.StartSession();

        Assert.Equal(InterviewSessionStatus.InProgress, session.Status);
        Assert.Throws<InvalidOperationException>(() => session.StartSession());
    }

    [Fact]
    public void AskQuestion_WhenNotStarted_ThrowsInvalidOperationException()
    {
        var session = new InterviewSession(Guid.NewGuid(), Guid.NewGuid(), _defaultConfig);
        var question = new InterviewQuestion("Explain Dependency Injection.", InterviewQuestionType.Theory, QuestionDifficultyLevel.Medium, "Criteria");

        Assert.Throws<InvalidOperationException>(() => session.AskQuestion(question));
    }

    [Fact]
    public void CompleteSession_SetsStatusCompletedAndFinalScore()
    {
        var session = new InterviewSession(Guid.NewGuid(), Guid.NewGuid(), _defaultConfig);
        session.StartSession();
        var score = new EvaluationScore(88);

        session.CompleteSession(score, "Strong Hire");

        Assert.Equal(InterviewSessionStatus.Completed, session.Status);
        Assert.Equal(score, session.FinalScore);
        Assert.Equal("Strong Hire", session.Recommendation);
    }

    [Fact]
    public void RecordProctoringIncident_ExceedingStrikeLimit_AutoTerminatesSession()
    {
        var session = new InterviewSession(Guid.NewGuid(), Guid.NewGuid(), _defaultConfig);
        session.StartSession();

        var incident1 = new ProctoringIncident(ProctoringViolationType.TabSwitch, "Tab switch 1", true);
        var incident2 = new ProctoringIncident(ProctoringViolationType.WindowBlur, "Window blur 2", true);
        var incident3 = new ProctoringIncident(ProctoringViolationType.TabSwitch, "Tab switch 3", true);

        session.RecordProctoringIncident(incident1);
        session.RecordProctoringIncident(incident2);
        Assert.Equal(InterviewSessionStatus.InProgress, session.Status);

        session.RecordProctoringIncident(incident3);
        Assert.Equal(InterviewSessionStatus.Terminated, session.Status);
    }
}
