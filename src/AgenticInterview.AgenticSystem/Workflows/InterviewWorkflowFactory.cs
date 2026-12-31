using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Hosting;
using AgenticInterview.AgenticSystem.Realtime;
using AgenticInterview.AgenticSystem.Tools;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.Options;

namespace AgenticInterview.AgenticSystem.Workflows;

/// <summary>Builds the workflow that conducts one interview.</summary>
public sealed class InterviewWorkflowFactory(
    InterviewAgentFactory agentFactory,
    InterviewBroadcaster broadcaster,
    AgentRunner runner,
    QuestionPicker questions,
    ICommandSender sender,
    IOptions<InterviewOptions> options)
{
    /// <summary>The human in the loop: the workflow halts here until the candidate replies.</summary>
    public static readonly RequestPort<CandidatePrompt, CandidateReply> Candidate =
        RequestPort.Create<CandidatePrompt, CandidateReply>("candidate");

    public Workflow Create(InterviewBlackboard blackboard)
    {
        var agents = agentFactory.Create(blackboard.Brief, () => blackboard.QuestionsToAvoid);
        var plan = InterviewPlan.For(blackboard.Brief.Configuration, options.Value);

        ExecutorBinding candidate = Candidate;
        ExecutorBinding welcome = new WelcomeExecutor(blackboard, broadcaster);
        ExecutorBinding router = new TurnRouter(blackboard, plan);
        ExecutorBinding technical = new InterviewerExecutor(
            "technical-interviewer", agents.TechnicalInterviewer, agents.CodeReviewer, behavioral: false, blackboard, broadcaster, runner, questions);
        ExecutorBinding behavioral = new InterviewerExecutor(
            "behavioral-interviewer", agents.BehavioralInterviewer, agents.CodeReviewer, behavioral: true, blackboard, broadcaster, runner, questions);
        ExecutorBinding observer = new ObserverExecutor(agents.Observer, blackboard, broadcaster, runner);
        ExecutorBinding factChecker = new FactCheckExecutor(agents.FactChecker, blackboard, broadcaster, runner);
        ExecutorBinding proctor = new ProctorExecutor(agents.Proctor, blackboard, broadcaster, runner, sender);
        ExecutorBinding farewell = new FarewellExecutor(agents.Moderator, blackboard, broadcaster, runner);
        ExecutorBinding evaluation = new EvaluationExecutor(agents.Evaluator, blackboard, runner);

        return new WorkflowBuilder(welcome)
            .WithName("interview")
            .WithDescription("Conducts, observes and evaluates one interview.")
            .AddEdge(welcome, candidate)
            .AddEdge(candidate, router)
            .AddEdge<InterviewTurn>(router, technical, turn => turn!.Phase == InterviewPhase.Technical, "technical phase")
            .AddEdge<InterviewTurn>(router, behavioral, turn => turn!.Phase == InterviewPhase.Behavioral, "behavioral phase")
            .AddEdge<InterviewTurn>(router, farewell, turn => turn!.Phase == InterviewPhase.Closing, "closing")
            .AddEdge<InterviewTurn>(router, observer, turn => turn!.Reply.Answer is not null, "every answer")
            .AddEdge<InterviewTurn>(router, factChecker, turn => turn is { Phase: InterviewPhase.Technical, Reply.Answer: not null }, "technical answers")
            .AddEdge<InterviewTurn>(router, proctor, turn => turn!.Incidents.Count > 0, "on incidents")
            .AddEdge(technical, candidate)
            .AddEdge(behavioral, candidate)
            .AddEdge(farewell, evaluation)
            .WithOutputFrom(evaluation)
            .WithOpenTelemetry()
            .Build();
    }
}
