namespace AgenticInterview.Domain.ValueObjects;

/// <summary>Scores from 0 to 100. A part that was not covered has no score, because zero would look like a failure.</summary>
public sealed record InterviewEvaluation
{
    private const double TechnicalWeight = 0.7;

    public InterviewEvaluation(int? technicalScore, int? behavioralScore, string recommendation)
    {
        TechnicalScore = InRange(technicalScore, nameof(technicalScore));
        BehavioralScore = InRange(behavioralScore, nameof(behavioralScore));
        ArgumentException.ThrowIfNullOrWhiteSpace(recommendation);
        Recommendation = recommendation;
    }

    public int? TechnicalScore { get; private init; }

    public int? BehavioralScore { get; private init; }

    public string Recommendation { get; private init; }

    public int CompositeScore => (TechnicalScore, BehavioralScore) switch
    {
        ({ } technical, { } behavioral) => (int)Math.Round(
            (technical * TechnicalWeight) + (behavioral * (1 - TechnicalWeight)), MidpointRounding.AwayFromZero),
        _ => TechnicalScore ?? BehavioralScore ?? 0
    };

    private static int? InRange(int? score, string parameter)
    {
        if (score is { } value)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value, parameter);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 100, parameter);
        }

        return score;
    }
}
