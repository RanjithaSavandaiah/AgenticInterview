using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.Domain.Tests;

public sealed class DeliveryStatisticsTests
{
    private static readonly DateTimeOffset Now = new(2026, 3, 10, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Only_what_the_candidate_said_is_counted()
    {
        var statistics = DeliveryStatistics.From(
        [
            new TranscriptEntry("Moderator", "Um, basically, hello.", Now),
            new TranscriptEntry("Candidate", "Um, I basically wrote C# and, you know, um, SQL.", Now, SpokenSeconds: 6),
            new TranscriptEntry("Candidate", "It's fine.", Now)
        ]);

        Assert.Equal((2, 6, 100), (statistics.Answers, statistics.AverageWordsPerAnswer, statistics.WordsPerMinute));
        Assert.Equal([new FillerWord("um", 2), new FillerWord("basically", 1), new FillerWord("you know", 1)], statistics.FillerWords);
    }

    [Fact]
    public void Silence_has_no_pace()
    {
        var statistics = DeliveryStatistics.From([]);

        Assert.Equal((0, 0, null), (statistics.Answers, statistics.AverageWordsPerAnswer, statistics.WordsPerMinute));
    }
}
