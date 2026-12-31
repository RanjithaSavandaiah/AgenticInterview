using AgenticInterview.Domain.Enums;

namespace AgenticInterview.AgenticSystem.Tests;

public sealed class QuestionPickerTests : IDisposable
{
    private readonly InterviewWorld _world = new();

    [Fact]
    public async Task Suggestions_match_the_topic_first_and_are_never_behavioral() =>
        Assert.Equal(
            ["How do indexes work?", "What is a struct?"],
            await _world.Questions.SuggestAsync(QuestionDifficultyLevel.Easy, "databases"));

    [Fact]
    public async Task The_next_question_has_not_been_asked_before()
    {
        Assert.Equal("What is a struct?", await _world.Questions.NextAsync(behavioral: false, new HashSet<string>(), default));
        Assert.Equal("How do indexes work?", await _world.Questions.NextAsync(behavioral: false, new HashSet<string> { "What is a struct?" }, default));
        Assert.Equal("Can you describe a mistake?", await _world.Questions.NextAsync(behavioral: true, new HashSet<string>(), default));
    }

    [Fact]
    public async Task There_is_always_a_question()
    {
        var question = await _world.Questions.NextAsync(behavioral: true, new HashSet<string> { "Can you describe a mistake?" }, default);

        Assert.EndsWith("?", question);
    }

    public void Dispose() => _world.Dispose();
}
