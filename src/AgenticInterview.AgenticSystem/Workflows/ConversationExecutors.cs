using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Conversation;
using AgenticInterview.AgenticSystem.Realtime;
using AgenticInterview.AgenticSystem.Tools;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace AgenticInterview.AgenticSystem.Workflows;

/// <summary>Opens the interview. The greeting is fixed so that the candidate hears it without delay.</summary>
internal sealed class WelcomeExecutor(InterviewBlackboard blackboard, InterviewBroadcaster broadcaster)
    : Executor<InterviewStart, CandidatePrompt>("welcome")
{
    public override async ValueTask<CandidatePrompt> HandleAsync(
        InterviewStart message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        var greeting =
            $"Hi {blackboard.Brief.FirstName}, good to meet you! I'm {AgentCatalog.Moderator.FirstName}. We're AI interviewers, " +
            $"so there's no need to be nervous, and you can take all the time you need. {Agenda(blackboard.Brief.Configuration)} " +
            "To get us started, could you tell me a bit about yourself and what you've been working on lately?";

        await broadcaster.PostAsync(blackboard, AgentCatalog.Moderator.Name, greeting, TranscriptAudience.Everyone, cancellationToken);
        return new CandidatePrompt(greeting);
    }

    private static string Agenda(InterviewConfiguration configuration) => configuration switch
    {
        { HasTechnicalPart: true, HasBehavioralPart: true } =>
            $"You'll talk to {AgentCatalog.TechnicalInterviewer.FirstName} about the technical side first, and then to " +
            $"{AgentCatalog.BehavioralInterviewer.FirstName} about how you work with others.",
        { HasTechnicalPart: true } => $"{AgentCatalog.TechnicalInterviewer.FirstName} will take you through the technical part.",
        _ => $"{AgentCatalog.BehavioralInterviewer.FirstName} would like to hear about you and how you work."
    };
}

/// <summary>Decides which phase the next turn belongs to.</summary>
internal sealed class TurnRouter(InterviewBlackboard blackboard, InterviewPlan plan)
    : Executor<CandidateReply, InterviewTurn>("turn-router")
{
    private const string ProgressKey = "progress";

    public override async ValueTask<InterviewTurn> HandleAsync(
        CandidateReply message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        var progress = await context.ReadOrInitStateAsync(ProgressKey, () => InterviewProgress.Initial, cancellationToken);
        var next = progress.Advance(message, plan);
        await context.QueueStateUpdateAsync(ProgressKey, next, cancellationToken);
        return new InterviewTurn(next.Phase, message, blackboard.TakeIncidents(), next.QuestionsLeft(plan));
    }
}

/// <summary>Asks the next question, after a review of any code the candidate has just submitted.</summary>
internal sealed class InterviewerExecutor(
    string id,
    AIAgent interviewer,
    AIAgent codeReviewer,
    bool behavioral,
    InterviewBlackboard blackboard,
    InterviewBroadcaster broadcaster,
    AgentRunner runner,
    QuestionPicker questions) : Executor<InterviewTurn, CandidatePrompt>(id)
{
    public override async ValueTask<CandidatePrompt> HandleAsync(
        InterviewTurn message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        var snapshot = blackboard.Snapshot();
        var conversation = snapshot.ToConversation();
        if (message.Reply.Code is { } code && await ReviewAsync(code, cancellationToken) is { } review)
        {
            conversation.Add(new ChatMessage(ChatRole.User, $"(Reviewer's notes on the submitted code, not visible to the candidate: {review})"));
        }

        // Somebody who asked for help is supposed to hear the same question again.
        blackboard.QuestionsToAvoid = message.Reply.KeepsQuestionOpen ? [] : snapshot.Questions();
        var isFirstQuestion = snapshot.Transcript.All(entry => entry.Speaker != interviewer.Name);
        var question = await runner.AskAsync(interviewer, conversation, cancellationToken, ConversationCues.For(message, isFirstQuestion))
            ?? await questions.NextAsync(behavioral, AlreadyAsked(snapshot), cancellationToken);

        await broadcaster.PostAsync(blackboard, interviewer.Name!, question, TranscriptAudience.Everyone, cancellationToken);
        return new CandidatePrompt(question);
    }

    private async Task<string?> ReviewAsync(string code, CancellationToken cancellationToken)
    {
        var review = await runner.AskAsync(codeReviewer, [new ChatMessage(ChatRole.User, code)], cancellationToken);
        if (review is not null)
        {
            await broadcaster.PostAsync(blackboard, codeReviewer.Name!, review, TranscriptAudience.Recruiters, cancellationToken);
        }

        return review;
    }

    private static HashSet<string> AlreadyAsked(LiveInterviewSnapshot snapshot) =>
        [with(StringComparer.OrdinalIgnoreCase), .. snapshot.Questions()];
}

/// <summary>Says goodbye before the evaluation starts, so the candidate is not left waiting in silence.</summary>
internal sealed class FarewellExecutor(
    AIAgent moderator, InterviewBlackboard blackboard, InterviewBroadcaster broadcaster, AgentRunner runner)
    : Executor<InterviewTurn, InterviewConcluded>("farewell")
{
    private const string DefaultFarewell = "Thank you for your time today. That was our last question, and your evaluation will be ready shortly.";

    public override async ValueTask<InterviewConcluded> HandleAsync(
        InterviewTurn message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        var farewell = await runner.AskAsync(moderator, [blackboard.Snapshot().ToDocument()], cancellationToken) ?? DefaultFarewell;
        await broadcaster.PostAsync(blackboard, moderator.Name!, farewell, TranscriptAudience.Everyone, cancellationToken);
        return new InterviewConcluded();
    }
}

internal sealed class EvaluationExecutor(AIAgent evaluator, InterviewBlackboard blackboard, AgentRunner runner)
    : Executor<InterviewConcluded, InterviewOutcome>("evaluation")
{
    public override async ValueTask<InterviewOutcome> HandleAsync(
        InterviewConcluded message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        var exchanges = blackboard.Snapshot().ToExchanges();
        var assessment = await runner.AskAsync<InterviewAssessment>(evaluator, [exchanges.ToDocument()], cancellationToken);
        return new InterviewOutcome(assessment?.ToDebrief(exchanges, blackboard.Brief.Configuration));
    }
}
