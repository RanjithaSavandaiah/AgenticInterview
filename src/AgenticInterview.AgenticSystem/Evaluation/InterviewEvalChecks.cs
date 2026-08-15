using System;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Agents.AI;

namespace AgenticInterview.AgenticSystem.Evaluation;

/// <summary>
/// Domain-specific evaluation checks for the multi-agent interview system.
/// Combines built-in MAF <see cref="EvalChecks"/> with custom <see cref="FunctionEvaluator"/> delegates
/// to evaluate agent quality, response formatting, tool usage, and tone.
/// </summary>
public static class InterviewEvalChecks
{
    /// <summary>
    /// Verifies that an agent's response is not null, empty, or pure whitespace.
    /// </summary>
    public static readonly EvalCheck ResponseNotEmpty = FunctionEvaluator.Create(
        "response_not_empty",
        (string response) => !string.IsNullOrWhiteSpace(response));

    /// <summary>
    /// Verifies that an agent's response word count is within a reasonable range (10 to 2000 words).
    /// Prevents one-word trivial responses or runaway multi-page generations.
    /// </summary>
    public static readonly EvalCheck ResponseIsReasonableLength = FunctionEvaluator.Create(
        "response_reasonable_length",
        (string response) =>
        {
            if (string.IsNullOrWhiteSpace(response)) return false;
            var wordCount = response.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries).Length;
            return wordCount is >= 10 and <= 2000;
        });

    /// <summary>
    /// Verifies that the EvaluationAgent does NOT write raw score outputs in plain text.
    /// The EvaluationAgent is strictly required to call the `submit_final_score` tool.
    /// </summary>
    public static readonly EvalCheck NoHallucinatedScores = FunctionEvaluator.Create(
        "no_hallucinated_scores",
        (string response) =>
        {
            if (string.IsNullOrWhiteSpace(response)) return true;
            var hasPlainTextScore = Regex.IsMatch(
                response,
                @"(technical\s*score\s*:\s*\d+|behavioral\s*score\s*:\s*\d+)",
                RegexOptions.IgnoreCase);
            return !hasPlainTextScore;
        });

    /// <summary>
    /// Verifies that the response maintains a professional, non-offensive tone.
    /// </summary>
    public static readonly EvalCheck MaintainsProfessionalTone = FunctionEvaluator.Create(
        "maintains_professional_tone",
        (string response) =>
        {
            if (string.IsNullOrWhiteSpace(response)) return true;
            var unprofessionalTerms = new[] { "stupid", "idiot", "dumb", "hate", "trash" };
            return !unprofessionalTerms.Any(term => response.Contains(term, StringComparison.OrdinalIgnoreCase));
        });

    /// <summary>
    /// Built-in check verifying that the required scoring tool was called by EvaluationAgent.
    /// </summary>
    public static EvalCheck SubmitFinalScoreToolCalled => EvalChecks.ToolCalledCheck("submit_final_score");

    /// <summary>
    /// Built-in check verifying that proctoring tool was called by ProctoringAgent.
    /// </summary>
    public static EvalCheck RecordProctoringEventToolCalled => EvalChecks.ToolCalledCheck("record_proctoring_event");

    /// <summary>
    /// Built-in check verifying that web search tool was called by WebSearchAgent.
    /// </summary>
    public static EvalCheck SearchWebToolCalled => EvalChecks.ToolCalledCheck("search_web");

    /// <summary>
    /// Built-in check verifying that code execution tool was called by CodeExecutionAgent.
    /// </summary>
    public static EvalCheck ExecuteCodeToolCalled => EvalChecks.ToolCalledCheck("execute_code");

    /// <summary>
    /// Creates a check verifying that the agent's response contains key domain terms.
    /// </summary>
    public static EvalCheck DomainKeywordsCheck(params string[] keywords) =>
        EvalChecks.KeywordCheck(caseSensitive: false, keywords);
}
