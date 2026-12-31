using System.Text.RegularExpressions;

namespace AgenticInterview.AgenticSystem.Guardrails;

/// <summary>Closed, so the compiler knows both outcomes and reports any switch that forgets one.</summary>
public closed record GuardedOutput;

public sealed record AcceptedOutput(string Text) : GuardedOutput;

public sealed record RejectedOutput(string Reason) : GuardedOutput;

/// <summary>Checks what an agent wants to say before anyone sees it.</summary>
public static partial class AgentOutputGuard
{
    private const int MaxLength = 4_000;

    public static GuardedOutput Check(string? output)
    {
        var text = output?.Trim() ?? string.Empty;
        if (text.Length == 0)
        {
            return new RejectedOutput("The response was empty.");
        }

        if (text.Contains(Agents.AgentInstructions.ConfidentialityMarker, StringComparison.OrdinalIgnoreCase))
        {
            return new RejectedOutput("The response repeated internal instructions.");
        }

        var redacted = CardNumber().Replace(SocialSecurityNumber().Replace(text, "[redacted]"), "[redacted]");
        return new AcceptedOutput(redacted.Length > MaxLength ? redacted[..MaxLength] : redacted);
    }

    [GeneratedRegex(@"\b\d{3}-\d{2}-\d{4}\b")]
    private static partial Regex SocialSecurityNumber();

    [GeneratedRegex(@"\b(?:\d{4}[- ]?){3}\d{4}\b")]
    private static partial Regex CardNumber();
}
