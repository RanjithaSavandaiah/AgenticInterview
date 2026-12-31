namespace AgenticInterview.Domain.ValueObjects;

/// <summary>Feedback on one answer.</summary>
/// <param name="Quote">Words of the candidate that the feedback refers to. Only present if they were really said.</param>
/// <param name="StrongerAnswer">How the same answer could have been given better.</param>
public sealed record AnswerReview(int Number, string Question, string Answer, int Score, string Feedback, string? Quote, string StrongerAnswer);

public enum LearningPointKind
{
    Strength,
    Improvement,

    /// <summary>A topic worth practicing. The next interview comes back to it.</summary>
    PracticeTopic
}

public sealed record LearningPoint(LearningPointKind Kind, string Text);

/// <summary>Everything the evaluator has to say after an interview.</summary>
public sealed record InterviewDebrief(
    InterviewEvaluation Evaluation,
    IReadOnlyList<AnswerReview> Answers,
    IReadOnlyList<LearningPoint> LearningPoints);
