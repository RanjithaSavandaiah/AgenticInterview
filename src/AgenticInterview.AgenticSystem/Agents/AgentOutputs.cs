using System.ComponentModel;
using AgenticInterview.AgenticSystem.Guardrails;
using AgenticInterview.AgenticSystem.Workflows;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.AgenticSystem.Agents;

internal sealed record FactCheck(
    [property: Description("True only if a claim is clearly wrong.")] bool HasFindings,
    [property: Description("Which claim is wrong and what is correct instead.")] string? Finding);

internal sealed record AnswerAssessment(
    [property: Description("Number of the question")] int Number,
    [property: Description("0 to 100")] int Score,
    string? Feedback,
    [property: Description("Copied word for word from the answer, or null")] string? Quote,
    string? StrongerAnswer);

internal sealed record InterviewAssessment(
    [property: Description("0 to 100, or null if there was no technical part")] int? TechnicalScore,
    [property: Description("0 to 100, or null if there was no behavioral part")] int? BehavioralScore,
    [property: Description("Two to four sentences")] string? Recommendation,
    IReadOnlyList<AnswerAssessment>? Answers = null,
    IReadOnlyList<string>? Strengths = null,
    IReadOnlyList<string>? Improvements = null,
    IReadOnlyList<string>? PracticeTopics = null)
{
    private const int MaxPointsPerKind = 3;
    private const int MaxPointLength = 300;

    // Topics become part of the instructions of the next interview, so they are kept as short as real topics are.
    private const int MaxTopicLength = 60;

    /// <summary>Turns model output into domain values, or <c>null</c> if it cannot be trusted.</summary>
    public InterviewDebrief? ToDebrief(IReadOnlyList<Exchange> exchanges, InterviewConfiguration configuration)
    {
        var technical = configuration.HasTechnicalPart ? TechnicalScore : null;
        var behavioral = configuration.HasBehavioralPart ? BehavioralScore : null;
        if (!IsScore(technical) || !IsScore(behavioral) || (technical ?? behavioral) is null
            || AgentOutputGuard.Check(Recommendation) is not AcceptedOutput { Text: var recommendation })
        {
            return null;
        }

        return new InterviewDebrief(
            new InterviewEvaluation(technical, behavioral, recommendation),
            [.. exchanges.Join(Answers ?? [], exchange => exchange.Number, answer => answer.Number, Review).OfType<AnswerReview>().DistinctBy(review => review.Number)],
            [
                .. Points(LearningPointKind.Strength, Strengths, MaxPointLength),
                .. Points(LearningPointKind.Improvement, Improvements, MaxPointLength),
                .. Points(LearningPointKind.PracticeTopic, PracticeTopics, MaxTopicLength)
            ]);
    }

    private static AnswerReview? Review(Exchange exchange, AnswerAssessment answer) =>
        IsScore(answer.Score)
        && AgentOutputGuard.Check(answer.Feedback) is AcceptedOutput { Text: var feedback }
        && AgentOutputGuard.Check(answer.StrongerAnswer) is AcceptedOutput { Text: var strongerAnswer }
            ? new AnswerReview(
                exchange.Number, exchange.Question, exchange.Answer, answer.Score, feedback, VerifiedQuote(answer.Quote, exchange.Answer), strongerAnswer)
            : null;

    /// <summary>Models like to improve quotes. Only words that were really said may be attributed to the candidate.</summary>
    private static string? VerifiedQuote(string? quote, string answer)
    {
        var trimmed = quote?.Trim(' ', '"', '“', '”', '.');
        return !string.IsNullOrEmpty(trimmed) && answer.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ? trimmed : null;
    }

    private static IEnumerable<LearningPoint> Points(LearningPointKind kind, IReadOnlyList<string>? texts, int maxLength) =>
        (texts ?? [])
            .Select(text => CandidateInputGuard.Clean(text, maxLength).Text)
            .Where(text => text.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(MaxPointsPerKind)
            .Select(text => new LearningPoint(kind, text));

    private static bool IsScore(int? score) => score is null or (>= 0 and <= 100);
}
