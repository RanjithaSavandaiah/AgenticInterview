using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using Microsoft.Extensions.AI;

namespace AgenticInterview.AgenticSystem.Workflows;

/// <summary>A question together with everything the candidate said until the next one.</summary>
public sealed record Exchange(int Number, string Question, string Answer);

public static class Transcripts
{
    /// <summary>
    /// The spoken conversation as chat messages. Keeping one message per utterance preserves roles, so
    /// candidate text never ends up in an instruction, and lets the compaction strategy drop old turns.
    /// </summary>
    public static List<ChatMessage> ToConversation(this LiveInterviewSnapshot snapshot) =>
        [.. Spoken(snapshot).Select(entry => new ChatMessage(entry.IsFromCandidate ? ChatRole.User : ChatRole.Assistant, entry.Content))];

    /// <summary>The conversation as one document, for agents that judge it instead of taking part.</summary>
    public static ChatMessage ToDocument(this LiveInterviewSnapshot snapshot) =>
        new(ChatRole.User, "Transcript:\n" + string.Join('\n', Spoken(snapshot).Select(entry => $"{entry.Speaker}: {entry.Content}")));

    public static ChatMessage ToDocument(this IReadOnlyList<Exchange> exchanges) =>
        new(ChatRole.User, string.Join("\n\n", exchanges.Select(exchange =>
            $"Question {exchange.Number}: {exchange.Question}\nAnswer {exchange.Number}: {exchange.Answer}")));

    /// <summary>Everything the interviewers have asked so far.</summary>
    public static IReadOnlyList<string> Questions(this LiveInterviewSnapshot snapshot) =>
        [.. Spoken(snapshot).Where(entry => !entry.IsFromCandidate).Select(entry => entry.Content)];

    /// <summary>Pairs questions with answers. A question nobody answered, such as the farewell, is left out.</summary>
    public static IReadOnlyList<Exchange> ToExchanges(this LiveInterviewSnapshot snapshot)
    {
        var exchanges = new List<Exchange>();
        string? question = null;
        foreach (var entry in Spoken(snapshot))
        {
            if (!entry.IsFromCandidate)
            {
                question = entry.Content;
            }
            else if (question is not null)
            {
                exchanges.Add(new Exchange(exchanges.Count + 1, question, entry.Content));
                question = null;
            }
            else if (exchanges is [.., var last])
            {
                exchanges[^1] = last with { Answer = $"{last.Answer}\n{entry.Content}" };
            }
        }

        return exchanges;
    }

    private static IEnumerable<TranscriptEntry> Spoken(LiveInterviewSnapshot snapshot) =>
        snapshot.Transcript.Where(entry =>
            entry.Audience == TranscriptAudience.Everyone && entry.Speaker != AgentCatalog.Proctor.Name);
}
