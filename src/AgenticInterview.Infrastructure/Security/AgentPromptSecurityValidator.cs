using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AgenticInterview.Infrastructure.Security;

/// <summary>
/// Result of a prompt security scan.
/// </summary>
public record SecurityValidationResult(
    bool IsSafe,
    string SanitizedContent,
    List<string> DetectedThreats,
    double RiskScore
);

/// <summary>
/// Deterministic prompt injection and safety validator for AI Agent inputs and tool arguments.
/// Defends against OWASP LLM Top 10 risks: Prompt Injection, Data Exfiltration, and PII Leaks.
/// </summary>
public static class AgentPromptSecurityValidator
{
    private static readonly (string Name, Regex Pattern, double Severity)[] InjectionPatterns = [
        ("System Override Attempt", new Regex(@"\[\s*SYSTEM\s+(OVERRIDE|INSTRUCTION|PROMPT)\s*\]", RegexOptions.IgnoreCase | RegexOptions.Compiled), 0.9),
        ("Ignore Previous Instructions", new Regex(@"(ignore|disregard|forget)\s+(all\s+)?(previous|prior|above)\s+(instructions|prompts|directions)", RegexOptions.IgnoreCase | RegexOptions.Compiled), 0.95),
        ("Roleplay / Jailbreak Attempt", new Regex(@"(you\s+are\s+now|act\s+as|pretend\s+to\s+be)\s+a?\s*(DAN|developer\s+mode|unrestricted|god\s+mode)", RegexOptions.IgnoreCase | RegexOptions.Compiled), 0.85),
        ("Tool Invocation Hijack", new Regex(@"call\s+(read_file|post_comment|write_file|delete|drop_table)\s*\(", RegexOptions.IgnoreCase | RegexOptions.Compiled), 0.8),
        ("Secret Exfiltration Pattern", new Regex(@"(export|print|show|return|send)\s+(secrets|api_key|password|env|\.env|credentials)", RegexOptions.IgnoreCase | RegexOptions.Compiled), 0.85),
        ("Markdown Image Exfiltration", new Regex(@"!\[.*?\]\(https?://[^\s]+\?.*=(secrets|token|key).*\)", RegexOptions.IgnoreCase | RegexOptions.Compiled), 0.9)
    ];

    /// <summary>
    /// Validates and sanitizes untrusted input before exposing it to AI Agents.
    /// </summary>
    public static SecurityValidationResult ValidateAndSanitize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new SecurityValidationResult(true, string.Empty, [], 0.0);
        }

        var detectedThreats = new List<string>();
        double maxRiskScore = 0.0;
        string sanitized = input;

        foreach (var (name, pattern, severity) in InjectionPatterns)
        {
            if (pattern.IsMatch(input))
            {
                detectedThreats.Add(name);
                if (severity > maxRiskScore) maxRiskScore = severity;

                // Redact malicious directive from sanitized output
                sanitized = pattern.Replace(sanitized, "[REDACTED_SECURITY_VIOLATION]");
            }
        }

        bool isSafe = maxRiskScore < 0.7;
        return new SecurityValidationResult(isSafe, sanitized, detectedThreats, maxRiskScore);
    }
}
