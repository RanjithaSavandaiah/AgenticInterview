using System;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using Xunit;

namespace AgenticInterview.Domain.Tests.Entities;

public class InterviewQuestionTests
{
    [Fact]
    public void InterviewQuestion_Constructor_InitializesPropertiesCorrectly()
    {
        var content = "Explain the difference between value types and reference types in C#.";
        var type = InterviewQuestionType.Theory;
        var difficulty = QuestionDifficultyLevel.Medium;
        var criteria = "Should mention stack vs heap allocation.";

        var question = new InterviewQuestion(content, type, difficulty, criteria);

        Assert.NotEqual(Guid.Empty, question.Id);
        Assert.Equal(content, question.Content);
        Assert.Equal(type, question.Type);
        Assert.Equal(difficulty, question.Difficulty);
        Assert.Equal(criteria, question.ExpectedAnswerCriteria);
        Assert.Null(question.Answer);
    }

    [Fact]
    public void RecordAnswer_WhenNoAnswerExists_SetsCandidateAnswer()
    {
        var question = new InterviewQuestion("What is dependency injection?", InterviewQuestionType.Theory, QuestionDifficultyLevel.Easy, "Criteria");
        var transcript = "Dependency injection is a software design pattern used to achieve Inversion of Control.";

        var answer = new CandidateAnswer(transcript);
        question.RecordAnswer(answer);

        Assert.NotNull(question.Answer);
        Assert.Equal(transcript, question.Answer.Transcript);
        Assert.Null(question.Answer.Score);
    }

    [Fact]
    public void RecordAnswer_WhenEvaluated_SetsScoreAndFeedback()
    {
        var question = new InterviewQuestion("Explain SOLID principles.", InterviewQuestionType.SystemDesign, QuestionDifficultyLevel.Hard, "Criteria");
        var answer = new CandidateAnswer("Single responsibility, Open-closed, Liskov substitution, Interface segregation, Dependency inversion.");

        var score = new EvaluationScore(95);
        var feedback = "Excellent explanation of all 5 principles.";

        answer.Evaluate(score, feedback);
        question.RecordAnswer(answer);

        Assert.NotNull(question.Answer);
        Assert.NotNull(question.Answer.Score);
        Assert.Equal(95, question.Answer.Score.Value);
        Assert.Equal(feedback, question.Answer.AiFeedback);
    }
}
