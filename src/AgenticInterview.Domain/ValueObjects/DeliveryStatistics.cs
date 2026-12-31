using System.Text.RegularExpressions;

namespace AgenticInterview.Domain.ValueObjects;

public sealed record FillerWord(string Word, int Count);

/// <summary>How the candidate spoke, as opposed to what they said. Counted, not judged by a model.</summary>
/// <param name="WordsPerMinute">Only measured for spoken answers.</param>
public sealed partial record DeliveryStatistics(
    int Answers,
    int AverageWordsPerAnswer,
    int? WordsPerMinute,
    IReadOnlyList<FillerWord> FillerWords)
{
    public static DeliveryStatistics From(IEnumerable<TranscriptEntry> transcript)
    {
        var answers = transcript.Where(entry => entry.IsFromCandidate).ToList();
        var spoken = answers.Where(answer => answer.SpokenSeconds > 0).ToList();
        var fillers = answers
            .SelectMany(answer => Filler().Matches(answer.Content))
            .CountBy(match => match.Value.ToLowerInvariant())
            .OrderByDescending(filler => filler.Value)
            .ThenBy(filler => filler.Key, StringComparer.Ordinal)
            .Select(filler => new FillerWord(filler.Key, filler.Value));

        return new DeliveryStatistics(
            answers.Count,
            answers.Count == 0 ? 0 : answers.Sum(CountWords) / answers.Count,
            spoken.Count == 0 ? null : 60 * spoken.Sum(CountWords) / spoken.Sum(answer => answer.SpokenSeconds!.Value),
            [.. fillers]);
    }

    private static int CountWords(TranscriptEntry answer) => Word().Count(answer.Content);

    [GeneratedRegex(@"[\p{L}\p{N}][\p{L}\p{N}'’#+.-]*")]
    private static partial Regex Word();

    // Only expressions that are nearly always filler. "Like" or "so" are often used properly.
    [GeneratedRegex(@"\b(um+|uh+|erm|hmm+|you know|i mean|kind of|sort of|basically|actually|literally)\b", RegexOptions.IgnoreCase)]
    private static partial Regex Filler();
}
