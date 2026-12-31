using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.Domain.Tests;

public sealed class InterviewEvaluationTests
{
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(100, 100, 100)]
    [InlineData(80, 60, 74)]
    [InlineData(75, 60, 71)]
    public void The_composite_score_weighs_technical_skills_higher(int technical, int behavioral, int expected) =>
        Assert.Equal(expected, new InterviewEvaluation(technical, behavioral, "Hire").CompositeScore);

    [Fact]
    public void A_single_part_counts_alone()
    {
        Assert.Equal(80, new InterviewEvaluation(80, null, "Hire").CompositeScore);
        Assert.Equal(60, new InterviewEvaluation(null, 60, "Hire").CompositeScore);
        Assert.Equal(0, new InterviewEvaluation(null, null, "Hire").CompositeScore);
    }

    [Theory]
    [InlineData(-1, 50)]
    [InlineData(101, 50)]
    [InlineData(50, -1)]
    [InlineData(50, 101)]
    public void Scores_outside_0_to_100_are_rejected(int technical, int behavioral) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new InterviewEvaluation(technical, behavioral, "Hire"));

    [Fact]
    public void A_recommendation_is_required() =>
        Assert.Throws<ArgumentException>(() => new InterviewEvaluation(50, 50, " "));
}
