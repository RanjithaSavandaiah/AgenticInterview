using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Workflows;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.AgenticSystem.Tests;

public sealed class InterviewProgressTests
{
    private static readonly CandidateReply Answer = new("Answer");

    [Theory]
    [InlineData(InterviewFocus.Mixed, InterviewLength.Full, 5, 3)]
    [InlineData(InterviewFocus.Mixed, InterviewLength.Quick, 3, 2)]
    [InlineData(InterviewFocus.Technical, InterviewLength.Full, 8, 0)]
    [InlineData(InterviewFocus.Coding, InterviewLength.Quick, 4, 0)]
    [InlineData(InterviewFocus.Behavioral, InterviewLength.Full, 0, 8)]
    [InlineData(InterviewFocus.RecruiterScreen, InterviewLength.Quick, 0, 4)]
    public void The_plan_follows_the_wishes_of_the_candidate(InterviewFocus focus, InterviewLength length, int technical, int behavioral)
    {
        var configuration = new InterviewConfiguration(30, 3, focus, Length: length);

        Assert.Equal(new InterviewPlan(technical, behavioral), InterviewPlan.For(configuration, new InterviewOptions()));
    }

    [Theory]
    [InlineData(2, 2, "Technical Technical Behavioral Behavioral Closing")]
    [InlineData(2, 0, "Technical Technical Closing")]
    [InlineData(0, 1, "Behavioral Closing")]
    public void Phases_advance_with_the_number_of_answers(int technical, int behavioral, string expected)
    {
        var phases = new List<InterviewPhase>();
        for (var progress = InterviewProgress.Initial; progress.Phase != InterviewPhase.Closing;)
        {
            progress = progress.Advance(Answer, new InterviewPlan(technical, behavioral));
            phases.Add(progress.Phase);
        }

        Assert.Equal(expected, string.Join(' ', phases));
    }

    [Theory]
    [InlineData(InterviewPhase.Introduction)]
    [InlineData(InterviewPhase.Technical)]
    [InlineData(InterviewPhase.Behavioral)]
    public void The_interview_can_end_in_every_phase(InterviewPhase phase) => Assert.Equal(
        InterviewPhase.Closing, new InterviewProgress(phase, 0).Advance(CandidateReply.EndInterview, new InterviewPlan(2, 2)).Phase);

    [Fact]
    public void Asking_for_help_does_not_use_up_a_question_but_has_a_limit()
    {
        var plan = new InterviewPlan(3, 0);
        var progress = new InterviewProgress(InterviewPhase.Technical, 1);
        var hint = new CandidateReply(Help: HelpRequest.Hint);

        var afterTwoHints = progress.Advance(hint, plan).Advance(new CandidateReply(Help: HelpRequest.Clarification), plan);

        Assert.Equal((1, 2), (afterTwoHints.AnswersInPhase, afterTwoHints.QuestionsLeft(plan)));
        Assert.Equal(2, afterTwoHints.Advance(hint, plan).AnswersInPhase);
        Assert.Equal(0, afterTwoHints.Advance(Answer, plan).HelpInRow);
        Assert.Equal(2, progress.Advance(new CandidateReply(Help: HelpRequest.Skip), plan).AnswersInPhase);
        Assert.Equal(InterviewPhase.Technical, InterviewProgress.Initial.Advance(hint, plan).Phase);
        Assert.Equal(0, InterviewProgress.Initial.QuestionsLeft(plan));
    }
}
