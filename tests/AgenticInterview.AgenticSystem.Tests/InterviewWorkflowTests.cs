using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Workflows;
using AgenticInterview.Application.Features.Interviews;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.AI;

namespace AgenticInterview.AgenticSystem.Tests;

public sealed class InterviewWorkflowTests : IDisposable
{
    private readonly InterviewWorld _world = new();
    private readonly InterviewBlackboard _blackboard;

    public InterviewWorkflowTests() => _blackboard = _world.NewBlackboard();

    [Fact]
    public async Task An_interview_runs_through_all_phases()
    {
        var running = RunAsync();

        await AnswerAsync("I am a backend developer.", after: AgentCatalog.Moderator);
        await AnswerAsync("It frees unreachable objects.", after: AgentCatalog.TechnicalInterviewer);
        await AnswerAsync("We talked it through.", after: AgentCatalog.BehavioralInterviewer);

        Assert.Equal(new InterviewEvaluation(90, 70, "Hire."), (await running)!.Evaluation);
        Assert.Equal(
            ["Moderator", "Candidate", "Technical Interviewer", "Candidate", "Behavioral Interviewer", "Candidate", "Moderator"],
            _blackboard.Snapshot().Transcript.Select(entry => entry.Speaker));
        Assert.Equal("Speaks clearly.", _blackboard.Snapshot().RecruiterSummary);
    }

    [Theory]
    [InlineData(InterviewFocus.Mixed, "Maya about the technical side first, and then to Daniel")]
    [InlineData(InterviewFocus.Coding, "Maya will take you through the technical part")]
    [InlineData(InterviewFocus.Behavioral, "Daniel would like to hear about you")]
    public async Task The_greeting_explains_what_is_coming(InterviewFocus focus, string expected)
    {
        var brief = InterviewWorld.Brief with { Configuration = new InterviewConfiguration(30, 3, focus) };
        var blackboard = new InterviewBlackboard(brief, _world.Clock);
        blackboard.TryReply(CandidateReply.EndInterview);

        await _world.Runner.RunAsync(blackboard, TestContext.Current.CancellationToken);

        var greeting = blackboard.Snapshot().Transcript[0].Content;
        Assert.StartsWith("Hi Ada, good to meet you! I'm Sofia. We're AI interviewers", greeting);
        Assert.Contains(expected, greeting);
    }

    [Fact]
    public async Task Interviewers_receive_the_conversation_with_roles()
    {
        var running = RunAsync();
        await AnswerAsync("I am a backend developer.", after: AgentCatalog.Moderator);
        await SaidAsync(AgentCatalog.TechnicalInterviewer);
        _blackboard.TryReply(CandidateReply.EndInterview);
        await running;

        var messages = _world.Model.CallsTo(AgentCatalog.TechnicalInterviewer)[0].Messages;
        Assert.Equal([ChatRole.Assistant, ChatRole.User], messages.Select(message => message.Role));
        Assert.Equal("I am a backend developer.", messages[^1].Text);
    }

    [Fact]
    public async Task Interviewers_react_to_the_last_answer_and_do_not_repeat_themselves()
    {
        const string first = "How does garbage collection work?";
        const string second = "And what is a generation?";
        using var world = new InterviewWorld(new InterviewOptions { TechnicalQuestions = 3, BehavioralQuestions = 1 });
        var blackboard = world.NewBlackboard();
        var drafts = new Queue<string>([first, "How does the garbage collection work?", second, first]);
        world.Model.On(AgentCatalog.TechnicalInterviewer, _ => drafts.Dequeue());
        var running = world.Runner.RunAsync(blackboard, TestContext.Current.CancellationToken);

        await ReplyAsync(AgentCatalog.Moderator.Name, new CandidateReply("I am a backend developer."));
        await ReplyAsync(first, new CandidateReply("No idea."));
        await ReplyAsync(second, new CandidateReply(Help: HelpRequest.Hint));
        await InterviewWorld.UntilAsync(() => drafts.Count == 0);
        blackboard.TryReply(CandidateReply.EndInterview);
        await running;

        var instructions = world.Model.CallsTo(AgentCatalog.TechnicalInterviewer).Select(call => call.Instructions).ToList();
        Assert.Equal(4, instructions.Count);
        Assert.Contains("introduce yourself", instructions[0]);
        Assert.Contains("does not know", instructions[1]);
        Assert.DoesNotContain("introduce yourself", instructions[1]);
        Assert.Contains("small nudge", instructions[^1]);

        async Task ReplyAsync(string afterSpeakerOrText, CandidateReply reply)
        {
            await InterviewWorld.UntilAsync(() => blackboard.Snapshot().Transcript.Any(
                entry => entry.Speaker == afterSpeakerOrText || entry.Content == afterSpeakerOrText));
            blackboard.TryReply(reply);
        }
    }

    [Fact]
    public async Task Thinking_time_does_not_advance_the_interview()
    {
        var running = RunAsync();
        await AnswerAsync("Hello.", after: AgentCatalog.Moderator);
        await SaidAsync(AgentCatalog.TechnicalInterviewer);

        _world.Clock.Advance(TimeSpan.FromMinutes(10));
        await Task.Delay(100, TestContext.Current.CancellationToken);

        Assert.False(running.IsCompleted);
        Assert.Equal("Technical Interviewer", _blackboard.Snapshot().Transcript[^1].Speaker);

        _world.Clock.Advance(TimeSpan.FromMinutes(20));
        Assert.NotNull(await running);
    }

    [Fact]
    public async Task Submitted_code_is_reviewed_before_the_next_question()
    {
        var running = RunAsync();
        await SaidAsync(AgentCatalog.Moderator);
        _blackboard.TryReply(new CandidateReply(Code: "for (;;)"));
        await SaidAsync(AgentCatalog.TechnicalInterviewer);
        _blackboard.TryReply(CandidateReply.EndInterview);
        await running;

        Assert.Equal("for (;;)", _world.Model.CallsTo(AgentCatalog.CodeReviewer)[0].Messages[0].Text);
        Assert.Contains("off by one", _world.Model.CallsTo(AgentCatalog.TechnicalInterviewer)[0].Messages[^1].Text);
        AssertInternalNote("Code Reviewer", "The loop is off by one.");
        Assert.Empty(_world.Model.CallsTo(AgentCatalog.Observer));
    }

    [Fact]
    public async Task Wrong_claims_are_noted_for_recruiters()
    {
        _world.Model.On(AgentCatalog.FactChecker, """{ "hasFindings": true, "finding": "Structs are value types." }""");
        var running = RunAsync();
        await AnswerAsync("Structs live on the heap.", after: AgentCatalog.Moderator);
        await SaidAsync(AgentCatalog.FactChecker);
        _blackboard.TryReply(CandidateReply.EndInterview);
        await running;

        AssertInternalNote("Fact Checker", "Structs are value types.");
    }

    [Fact]
    public async Task Incidents_are_explained_with_the_next_turn()
    {
        var incident = new PendingIncident(Guid.NewGuid(), ProctoringViolationType.TabSwitch);
        _blackboard.AddIncident(incident);
        var running = RunAsync();
        await AnswerAsync("Hello.", after: AgentCatalog.Moderator);
        await SaidAsync(AgentCatalog.Proctor);
        _blackboard.TryReply(CandidateReply.EndInterview);
        await running;

        Assert.Contains("TabSwitch", _world.Model.CallsTo(AgentCatalog.Proctor)[0].Messages[^1].Text);
        AssertInternalNote("Proctor", "The candidate briefly left the window.");
        _world.Sender.Verify(sender => sender.Send(
            It.Is<IRequest>(request => ((ExplainIncidentsCommand)request).IncidentIds.Single() == incident.Id),
            It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task The_interview_survives_a_complete_model_outage()
    {
        foreach (var agent in AgentCatalog.All)
        {
            _world.Model.On(agent, new Func<ModelCall, string>(_ => throw new HttpRequestException("down")));
        }

        _blackboard.AddIncident(new PendingIncident(Guid.NewGuid(), ProctoringViolationType.Copy));
        var running = RunAsync();
        await SaidAsync(AgentCatalog.Moderator);
        _blackboard.TryReply(new CandidateReply("Hello.", Code: "code"));
        await SaidAsync(AgentCatalog.TechnicalInterviewer);
        _blackboard.TryReply(new CandidateReply("A value type."));
        await SaidAsync(AgentCatalog.BehavioralInterviewer);
        _blackboard.TryReply(new CandidateReply("I deleted a table."));

        Assert.Null(await running);
        var transcript = _blackboard.Snapshot().Transcript.Select(entry => entry.Content).ToList();
        Assert.Contains("What is a struct?", transcript);
        Assert.Contains("Can you describe a mistake?", transcript);
        Assert.StartsWith("Thank you for your time", transcript[^1]);
        Assert.Null(_blackboard.Snapshot().RecruiterSummary);
    }

    [Fact]
    public async Task Terminating_stops_the_workflow()
    {
        var running = _world.Runner.RunAsync(_blackboard, _blackboard.Stopping);
        await SaidAsync(AgentCatalog.Moderator);

        _blackboard.Stop();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => running);
    }

    [Fact]
    public async Task Failures_outside_the_agents_end_the_workflow()
    {
        _world.Notifier
            .Setup(notifier => notifier.MessagePostedAsync(It.IsAny<Guid>(), It.IsAny<TranscriptEntry>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("The hub is gone."));

        await Assert.ThrowsAsync<InterviewWorkflowException>(RunAsync);
    }

    [Fact]
    public void The_diagram_shows_the_real_workflow()
    {
        var diagram = new WorkflowDiagram(_world.Workflows, _world.Clock);

        Assert.StartsWith("flowchart TD", diagram.Mermaid);
        Assert.StartsWith("digraph", diagram.Dot);
        foreach (var step in new[] { "welcome", "candidate", "turn-router", "technical-interviewer", "proctor", "evaluation" })
        {
            Assert.Contains(step, diagram.Dot);
        }
    }

    public void Dispose() => _world.Dispose();

    private Task<InterviewDebrief?> RunAsync() => _world.Runner.RunAsync(_blackboard, TestContext.Current.CancellationToken);

    private Task SaidAsync(AgentCard agent) => InterviewWorld.UntilAsync(
        () => _blackboard.Snapshot().Transcript.Any(entry => entry.Speaker == agent.Name));

    private async Task AnswerAsync(string answer, AgentCard after)
    {
        await SaidAsync(after);
        _blackboard.Post(TranscriptEntry.CandidateSpeaker, answer, TranscriptAudience.Everyone);
        _blackboard.TryReply(new CandidateReply(answer));
    }

    private void AssertInternalNote(string speaker, string content) => Assert.Contains(
        _blackboard.Snapshot().Transcript,
        entry => entry.Speaker == speaker && entry.Content == content && entry.Audience == TranscriptAudience.Recruiters);
}
