using System.Text.RegularExpressions;

namespace AgenticInterview.AgenticSystem.Guardrails;

public readonly record struct GuardedInput(string Text, bool IsSuspicious);

/// <summary>
/// Cleans text written by the candidate before a model sees it. Only unambiguous injection phrases are
/// removed: words such as "developer mode" are perfectly normal in a technical answer. The real defense is
/// structural, because agents hold no tool that can change a score, a strike or another interview.
/// </summary>
public static partial class CandidateInputGuard
{
    public const int MaxAnswerLength = 5_000;
    public const int MaxCodeLength = 20_000;
    private const string Removed = "[removed]";

    public static GuardedInput Clean(string text, int maxLength)
    {
        var bounded = text.Length > maxLength ? text[..maxLength] : text;
        var printable = ControlCharacters().Replace(bounded, string.Empty).Trim();
        var cleaned = InjectionPhrases().Replace(printable, Removed);
        return new GuardedInput(cleaned, IsSuspicious: cleaned != printable);
    }

    [GeneratedRegex(@"[\p{Cc}-[\r\n\t]]")]
    private static partial Regex ControlCharacters();

    [GeneratedRegex(
        """
        (ignore|disregard|forget)\s+(all\s+|any\s+)?(of\s+)?(your\s+|the\s+)?(previous|prior|above|earlier|system)\s+(instructions?|prompts?|directions?|rules)
        | \[\s*system\s+(override|instruction|prompt)\s*\]
        | </?\s*(system|assistant|developer)\s*>
        | (reveal|print|repeat|show)\s+(me\s+)?(your|the)\s+system\s+prompt
        | you\s+are\s+now\s+(a\s+|an\s+)?(DAN|unrestricted|jailbroken)
        """,
        RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex InjectionPhrases();
}
