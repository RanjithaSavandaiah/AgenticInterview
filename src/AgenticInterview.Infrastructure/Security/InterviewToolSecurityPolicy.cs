using System;
using System.Collections.Generic;

namespace AgenticInterview.Infrastructure.Security;

/// <summary>
/// Security classification for AI Agent tools based on data sensitivity and operational risk.
/// </summary>
public enum ToolRiskLevel
{
    SafeTransform,
    DataFetcher,
    PublicSink,
    PrivilegedSink
}

/// <summary>
/// Security evaluation result for tool execution attempts.
/// </summary>
public record ToolSecurityEvaluation(
    string ToolName,
    ToolRiskLevel RiskLevel,
    bool IsAllowed,
    bool RequiresApproval,
    string Reason,
    string Severity = "Info"
);

/// <summary>
/// Policy engine enforcing tool execution security boundaries according to MAF Security standards.
/// </summary>
public class InterviewToolSecurityPolicy
{
    private readonly Dictionary<string, ToolRiskLevel> _toolClassifications = new(StringComparer.OrdinalIgnoreCase)
    {
        { "search_candidate_resume", ToolRiskLevel.DataFetcher },
        { "get_candidate_code", ToolRiskLevel.DataFetcher },
        { "execute_candidate_code", ToolRiskLevel.DataFetcher },
        { "evaluate_answer", ToolRiskLevel.SafeTransform },
        { "generate_interview_report", ToolRiskLevel.PublicSink },
        { "report_proctoring_incident", ToolRiskLevel.PrivilegedSink },
        { "override_evaluation_score", ToolRiskLevel.PrivilegedSink },
        { "cancel_interview_session", ToolRiskLevel.PrivilegedSink }
    };

    public ToolSecurityEvaluation EvaluateToolExecution(string toolName, bool isContextUntrusted, bool userHasApproved = false)
    {
        if (!_toolClassifications.TryGetValue(toolName, out var riskLevel))
        {
            riskLevel = ToolRiskLevel.SafeTransform;
        }

        switch (riskLevel)
        {
            case ToolRiskLevel.SafeTransform:
            case ToolRiskLevel.DataFetcher:
                return new ToolSecurityEvaluation(toolName, riskLevel, true, false, "Tool is low-risk or data fetcher.");

            case ToolRiskLevel.PublicSink:
                if (isContextUntrusted && !userHasApproved)
                {
                    return new ToolSecurityEvaluation(
                        toolName, 
                        riskLevel, 
                        IsAllowed: false, 
                        RequiresApproval: true, 
                        "Public sink tool invoked under untrusted context. Approval required.",
                        Severity: "Warning"
                    );
                }
                return new ToolSecurityEvaluation(toolName, riskLevel, true, false, "Public sink execution approved.");

            case ToolRiskLevel.PrivilegedSink:
                if (isContextUntrusted && !userHasApproved)
                {
                    return new ToolSecurityEvaluation(
                        toolName, 
                        riskLevel, 
                        IsAllowed: false, 
                        RequiresApproval: true, 
                        "Privileged operation blocked in untrusted context. Requires explicit user approval.",
                        Severity: "Critical"
                    );
                }
                return new ToolSecurityEvaluation(toolName, riskLevel, true, false, "Privileged operation authorized.");

            default:
                return new ToolSecurityEvaluation(toolName, riskLevel, true, false, "Default approval.");
        }
    }
}
