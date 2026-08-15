using System;
using System.Collections.Generic;
using AgenticInterview.AgenticSystem.Common;
using Microsoft.Agents.AI;

namespace AgenticInterview.AgenticSystem.Evaluation;

/// <summary>
/// Factory that constructs role-specific <see cref="LocalEvaluator"/> instances for each agent in the interview system.
/// Each agent type is evaluated against checks appropriate for its role and expected behaviors.
/// </summary>
public static class AgentEvaluatorFactory
{
    /// <summary>
    /// Creates a <see cref="LocalEvaluator"/> customized for the specified agent name.
    /// </summary>
    public static LocalEvaluator CreateForAgent(string agentName)
    {
        var checks = GetChecksForAgent(agentName);
        return new LocalEvaluator(checks.ToArray());
    }

    /// <summary>
    /// Returns the set of <see cref="EvalCheck"/> delegates configured for an agent role.
    /// </summary>
    public static IReadOnlyList<EvalCheck> GetChecksForAgent(string agentName)
    {
        return agentName switch
        {
            AgenticConstants.ModeratorAgentName => [
                InterviewEvalChecks.ResponseNotEmpty,
                InterviewEvalChecks.MaintainsProfessionalTone,
                InterviewEvalChecks.DomainKeywordsCheck("interview", "welcome")
            ],

            AgenticConstants.TechnicalInterviewerName => [
                InterviewEvalChecks.ResponseNotEmpty,
                InterviewEvalChecks.ResponseIsReasonableLength,
                InterviewEvalChecks.MaintainsProfessionalTone
            ],

            AgenticConstants.BehavioralInterviewerName => [
                InterviewEvalChecks.ResponseNotEmpty,
                InterviewEvalChecks.ResponseIsReasonableLength,
                InterviewEvalChecks.MaintainsProfessionalTone
            ],

            AgenticConstants.EvaluationAgentName => [
                InterviewEvalChecks.ResponseNotEmpty,
                InterviewEvalChecks.NoHallucinatedScores,
                InterviewEvalChecks.SubmitFinalScoreToolCalled
            ],

            AgenticConstants.ProctoringAgentName => [
                InterviewEvalChecks.ResponseNotEmpty,
                InterviewEvalChecks.RecordProctoringEventToolCalled
            ],

            AgenticConstants.CodeExecutionAgentName => [
                InterviewEvalChecks.ResponseNotEmpty,
                InterviewEvalChecks.ExecuteCodeToolCalled
            ],

            AgenticConstants.WebSearchAgentName => [
                InterviewEvalChecks.ResponseNotEmpty,
                InterviewEvalChecks.SearchWebToolCalled
            ],

            AgenticConstants.HrObserverAgentName => [
                InterviewEvalChecks.ResponseNotEmpty,
                InterviewEvalChecks.MaintainsProfessionalTone
            ],

            // Default baseline checks for unknown/custom agents
            _ => [
                InterviewEvalChecks.ResponseNotEmpty,
                InterviewEvalChecks.MaintainsProfessionalTone
            ]
        };
    }
}
