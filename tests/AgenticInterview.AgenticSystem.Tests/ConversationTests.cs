using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Conversation;
using AgenticInterview.AgenticSystem.Workflows;

namespace AgenticInterview.AgenticSystem.Tests;

public sealed class ConversationTests
{
    private const string Question = "Which part of the payment service would break first under heavy load?";

    public static TheoryData<CandidateReply, string> Cues => new()
    {
        { new CandidateReply(Help: HelpRequest.Hint), "small nudge" },
        { new CandidateReply(Help: HelpRequest.Clarification), "in plain words" },
        { new CandidateReply(Help: HelpRequest.Skip), "different topic" },
        { new CandidateReply(Code: "return;"), "specific line" },
        { new CandidateReply("Honestly, I don't really know that one."), "does not know" },
        { new CandidateReply("I'm not sure about the details of that protocol, I would have to read about it before I say something wrong here."), "does not know" },
        { new CandidateReply("We used Kafka."), "one step deeper" },
        { new CandidateReply(string.Join(' ', Enumerable.Repeat("word", 200))), "interests you most" },
        { new CandidateReply(string.Join(' ', Enumerable.Repeat("word", 50))), "follow up on that detail" }
    };

    [Theory]
    [MemberData(nameof(Cues))]
    public void The_interviewer_is_told_how_to_react(CandidateReply reply, string expected) =>
        Assert.Contains(expected, ConversationCues.For(Turn(reply), isFirstQuestion: false));

    [Fact]
    public void The_first_and_the_last_question_are_announced()
    {
        var first = ConversationCues.For(Turn(new CandidateReply("Hello."), questionsLeft: 3), isFirstQuestion: true);
        var last = ConversationCues.For(Turn(new CandidateReply("Hello."), questionsLeft: 1), isFirstQuestion: false);
        var hint = ConversationCues.For(Turn(new CandidateReply(Help: HelpRequest.Hint), questionsLeft: 1), isFirstQuestion: false);

        Assert.Contains("introduce yourself", first);
        Assert.DoesNotContain("last question", first);
        Assert.Contains("last question", last);
        Assert.DoesNotContain("last question", hint);
    }

    [Theory]
    [InlineData(Question, null)]
    [InlineData("That makes sense. " + Question, null)]
    [InlineData("", "empty")]
    [InlineData("Tell me more about the payment service.", "exactly one question")]
    [InlineData("Why? How? When?", "several questions")]
    [InlineData("**Scaling**: what would you change?", "formatting")]
    [InlineData("- What would you change?", "formatting")]
    [InlineData("Great question! What would you change?", "sounds scripted")]
    [InlineData("Thank you for sharing. What would you change?", "sounds scripted")]
    public void Drafts_have_to_sound_like_a_person(string draft, string? objection) => AssertObjection(objection, draft);

    [Fact]
    public void Drafts_have_to_be_short_enough_to_say() =>
        AssertObjection("too long", string.Join(' ', Enumerable.Repeat("and", 90)) + " why?");

    [Fact]
    public void Questions_are_not_repeated_even_in_slightly_different_words()
    {
        AssertObjection("asked this before", "So, which part of the payment service would break first under really heavy load?", Question);
        AssertObjection(null, "How did you test the payment service?", Question);
        Assert.Equal(0, QuestionReview.Similarity("", ""));
    }

    private static void AssertObjection(string? expected, string draft, params string[] questionsToAvoid)
    {
        var review = QuestionReview.Check(draft, questionsToAvoid);

        Assert.Equal(expected is not null, review.ShouldReinvoke);
        if (expected is not null)
        {
            Assert.Contains(expected, review.Feedback);
        }
    }

    private static InterviewTurn Turn(CandidateReply reply, int questionsLeft = 2) => new(InterviewPhase.Technical, reply, [], questionsLeft);
}
