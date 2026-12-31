using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.AgenticSystem.Workflows;

public enum InterviewPhase
{
    Introduction,
    Technical,
    Behavioral,
    Closing
}

public sealed record InterviewStart;

/// <summary>The workflow pauses on this request until the candidate replies.</summary>
public sealed record CandidatePrompt(string Question);

/// <param name="QuestionsLeft">How many answers the current phase still takes, including the next one.</param>
public sealed record InterviewTurn(
    InterviewPhase Phase, CandidateReply Reply, IReadOnlyList<PendingIncident> Incidents, int QuestionsLeft);

public sealed record InterviewConcluded;

public sealed record InterviewOutcome(InterviewDebrief? Debrief);

/// <summary>How many questions each part of an interview has.</summary>
public sealed record InterviewPlan(int TechnicalQuestions, int BehavioralQuestions)
{
    public static InterviewPlan For(InterviewConfiguration configuration, InterviewOptions options)
    {
        // An interview with a single focus is as long as a mixed one.
        var total = options.TechnicalQuestions + options.BehavioralQuestions;
        var plan = configuration switch
        {
            { HasTechnicalPart: true, HasBehavioralPart: true } => new InterviewPlan(options.TechnicalQuestions, options.BehavioralQuestions),
            { HasTechnicalPart: true } => new InterviewPlan(total, 0),
            _ => new InterviewPlan(0, total)
        };

        return configuration.Length == InterviewLength.Quick
            ? new InterviewPlan((plan.TechnicalQuestions + 1) / 2, (plan.BehavioralQuestions + 1) / 2)
            : plan;
    }
}

/// <summary>Where the interview stands. Phases advance on answers given, never on time spent thinking.</summary>
public sealed record InterviewProgress(InterviewPhase Phase, int AnswersInPhase, int HelpInRow = 0)
{
    // Enough to be helpful, but the interview has to move on at some point.
    private const int MaxHelpPerQuestion = 2;

    public static InterviewProgress Initial { get; } = new(InterviewPhase.Introduction, 0);

    public int QuestionsLeft(InterviewPlan plan) => Phase switch
    {
        InterviewPhase.Technical => plan.TechnicalQuestions - AnswersInPhase,
        InterviewPhase.Behavioral => plan.BehavioralQuestions - AnswersInPhase,
        _ => 0
    };

    public InterviewProgress Advance(CandidateReply reply, InterviewPlan plan)
    {
        if (reply.EndsInterview)
        {
            return new InterviewProgress(InterviewPhase.Closing, 0);
        }

        if (reply.KeepsQuestionOpen && Phase != InterviewPhase.Introduction && HelpInRow < MaxHelpPerQuestion)
        {
            return this with { HelpInRow = HelpInRow + 1 };
        }

        var afterTechnical = new InterviewProgress(plan.BehavioralQuestions > 0 ? InterviewPhase.Behavioral : InterviewPhase.Closing, 0);
        var answers = AnswersInPhase + 1;
        return Phase switch
        {
            InterviewPhase.Introduction => plan.TechnicalQuestions > 0 ? new InterviewProgress(InterviewPhase.Technical, 0) : afterTechnical,
            InterviewPhase.Technical when answers >= plan.TechnicalQuestions => afterTechnical,
            InterviewPhase.Behavioral when answers >= plan.BehavioralQuestions => new InterviewProgress(InterviewPhase.Closing, 0),
            _ => new InterviewProgress(Phase, answers)
        };
    }
}
