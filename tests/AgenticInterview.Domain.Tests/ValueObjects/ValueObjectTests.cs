using System;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using Xunit;

namespace AgenticInterview.Domain.Tests.ValueObjects;

public class ValueObjectTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void EvaluationScore_WithValidScore_CreatesSuccessfully(int scoreValue)
    {
        var score = new EvaluationScore(scoreValue);
        Assert.Equal(scoreValue, score.Value);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void EvaluationScore_WithInvalidScore_ThrowsArgumentOutOfRangeException(int scoreValue)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new EvaluationScore(scoreValue));
    }

    [Fact]
    public void AdaptiveDifficultyState_Initialization_SetsProperties()
    {
        var state = new AdaptiveDifficultyState(QuestionDifficultyLevel.Medium, 75.0, 2);

        Assert.Equal(QuestionDifficultyLevel.Medium, state.CurrentLevel);
        Assert.Equal(75.0, state.RecentPerformanceAverage);
        Assert.Equal(2, state.QuestionsAskedAtCurrentLevel);
    }

    [Fact]
    public void InterviewConfiguration_Constructor_SetsDefaults()
    {
        var config = new InterviewConfiguration(
            45,
            [InterviewQuestionType.Theory, InterviewQuestionType.Coding],
            QuestionDifficultyLevel.Hard,
            true,
            5);

        Assert.Equal(45, config.DurationMinutes);
        Assert.Equal(2, config.AllowedQuestionTypes.Count);
        Assert.Equal(QuestionDifficultyLevel.Hard, config.StartingDifficulty);
        Assert.True(config.IsProctoringStrict);
        Assert.Equal(5, config.StrikeLimit);
    }
}
