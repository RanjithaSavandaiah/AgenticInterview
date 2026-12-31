using System.Text.RegularExpressions;
using AgenticInterview.AgenticSystem.Guardrails;
using Microsoft.Agents.AI;

namespace AgenticInterview.AgenticSystem.Conversation;

/// <summary>Decides whether a draft sounds like something an interviewer would say. If not, the reason goes back to the agent.</summary>
public static partial class QuestionReview
{
    private const int MaxWords = 90;
    private const int MaxQuestionMarks = 2;
    private const double SameQuestion = 0.7;

    public static LoopEvaluation Check(string? draft, IReadOnlyList<string> questionsToAvoid) => AgentOutputGuard.Check(draft) switch
    {
        RejectedOutput rejected => LoopEvaluation.Continue($"{rejected.Reason} Reply with a single interview question."),
        AcceptedOutput accepted when Objection(accepted.Text, questionsToAvoid) is { } objection => LoopEvaluation.Continue(objection),
        AcceptedOutput => LoopEvaluation.Stop()
    };

    private static string? Objection(string text, IReadOnlyList<string> questionsToAvoid) => text switch
    {
        _ when !text.Contains('?') => "Your reply must ask the candidate exactly one question.",
        _ when text.Count(character => character == '?') > MaxQuestionMarks => "You asked several questions at once. Ask only the most important one.",
        _ when Formatting().IsMatch(text) => "Your reply is spoken aloud. Remove all formatting and lists.",
        _ when StockPhrase().Match(text) is { Success: true } phrase => $"\"{phrase.Value}\" sounds scripted. React to what the candidate actually said, or ask directly.",
        _ when text.Split(' ').Length > MaxWords => "This is too long to say in one breath. Use at most three short sentences.",
        _ when questionsToAvoid.Any(earlier => Similarity(text, earlier) >= SameQuestion) => "You have asked this before. Ask about something else.",
        _ => null
    };

    /// <summary>The share of longer words that two texts have in common, from 0 to 1.</summary>
    internal static double Similarity(string first, string second)
    {
        var firstWords = LongWords(first);
        var secondWords = LongWords(second);
        var shared = firstWords.Count(secondWords.Contains);
        return shared == 0 ? 0 : (double)shared / (firstWords.Count + secondWords.Count - shared);
    }

    private static HashSet<string> LongWords(string text) =>
        [with(StringComparer.OrdinalIgnoreCase), .. LongWord().Matches(text).Select(match => match.Value)];

    [GeneratedRegex(@"\p{L}{4,}")]
    private static partial Regex LongWord();

    [GeneratedRegex(@"\*\*|^\s*([-*#]|\d+\.)\s", RegexOptions.Multiline)]
    private static partial Regex Formatting();

    [GeneratedRegex(@"\b(great|excellent|good) (question|answer)\b|\bthank(s| you) for (sharing|your answer|that answer)\b|\bas an ai (language )?model\b|\blet'?s (dive|delve)\b|\bcertainly[!,]", RegexOptions.IgnoreCase)]
    private static partial Regex StockPhrase();
}
