using System;
using System.Collections.Generic;
using System.Linq;

namespace AgenticInterview.AgenticSystem.Evaluation;

/// <summary>
/// Aggregated evaluation report for an entire multi-agent evaluation run or individual agent evaluation.
/// Contains pass/fail metrics, check counts, and failure details per agent.
/// </summary>
public record InterviewEvaluationReport
{
    /// <summary>
    /// Timestamp when the evaluation was executed.
    /// </summary>
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Per-agent evaluation summaries.
    /// </summary>
    public required IReadOnlyList<AgentEvalSummary> AgentResults { get; init; }

    /// <summary>
    /// Indicates whether all evaluated agents passed all checks.
    /// </summary>
    public bool AllPassed => AgentResults.All(agentResult => agentResult.Passed);

    /// <summary>
    /// Total number of evaluation checks run across all agents.
    /// </summary>
    public int TotalChecks => AgentResults.Sum(agentResult => agentResult.TotalChecks);

    /// <summary>
    /// Number of evaluation checks that passed across all agents.
    /// </summary>
    public int PassedChecks => AgentResults.Sum(agentResult => agentResult.PassedChecks);

    /// <summary>
    /// Overall pass percentage (0.0 to 100.0).
    /// </summary>
    public double PassPercentage => TotalChecks == 0 ? 100.0 : (double)PassedChecks / TotalChecks * 100.0;
}

/// <summary>
/// Evaluation summary for a single agent.
/// </summary>
public record AgentEvalSummary
{
    /// <summary>
    /// Name of the evaluated agent.
    /// </summary>
    public required string AgentName { get; init; }

    /// <summary>
    /// Indicates whether the agent passed all evaluation checks.
    /// </summary>
    public required bool Passed { get; init; }

    /// <summary>
    /// Total number of checks evaluated for this agent.
    /// </summary>
    public required int TotalChecks { get; init; }

    /// <summary>
    /// Number of checks that passed for this agent.
    /// </summary>
    public required int PassedChecks { get; init; }

    /// <summary>
    /// List of specific failure messages for any checks that failed.
    /// </summary>
    public required IReadOnlyList<string> FailureReasons { get; init; }
}
