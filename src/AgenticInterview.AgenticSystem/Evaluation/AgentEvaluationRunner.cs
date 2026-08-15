using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AgenticInterview.AgenticSystem.Agents;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AgenticInterview.AgenticSystem.Evaluation;

/// <summary>
/// Service for running role-based evaluation suites across agents in the system using MAF's built-in
/// evaluation framework extensions (<see cref="AgentEvaluationExtensions.EvaluateAsync"/>).
/// </summary>
public class AgentEvaluationRunner
{
    private readonly ILogger<AgentEvaluationRunner> _logger;

    public AgentEvaluationRunner(ILogger<AgentEvaluationRunner>? logger = null)
    {
        _logger = logger ?? NullLogger<AgentEvaluationRunner>.Instance;
    }

    /// <summary>
    /// Evaluates a single agent using the <see cref="LocalEvaluator"/> constructed for its role.
    /// Runs the agent against the provided test queries and produces an <see cref="AgentEvalSummary"/>.
    /// </summary>
    public async Task<AgentEvalSummary> EvaluateAgentAsync(
        IAgent agent,
        IEnumerable<string> testQueries,
        CancellationToken cancellationToken = default)
    {
        var queriesList = testQueries.ToList();
        if (queriesList.Count == 0)
        {
            return new AgentEvalSummary
            {
                AgentName = agent.Name,
                Passed = true,
                TotalChecks = 0,
                PassedChecks = 0,
                FailureReasons = []
            };
        }

        _logger.LogInformation("Running evaluation for agent '{AgentName}' with {QueryCount} queries", agent.Name, queriesList.Count);

        var evaluator = AgentEvaluatorFactory.CreateForAgent(agent.Name);

        try
        {
            // Call MAF's built-in EvaluateAsync extension method on the agent's ChatClientAgent harness
            AgentEvaluationResults results = await agent.HarnessAgent.EvaluateAsync(
                queriesList,
                evaluator,
                cancellationToken: cancellationToken);

            var failureReasons = new List<string>();
            if (!results.AllPassed)
            {
                if (!string.IsNullOrEmpty(results.Error))
                {
                    failureReasons.Add(results.Error);
                }
                else
                {
                    failureReasons.Add($"Agent '{agent.Name}' failed {results.Failed} out of {results.Total} evaluation items.");
                }
            }

            return new AgentEvalSummary
            {
                AgentName = agent.Name,
                Passed = results.AllPassed,
                TotalChecks = results.Total,
                PassedChecks = results.Passed,
                FailureReasons = failureReasons
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Evaluation failed for agent '{AgentName}'", agent.Name);
            return new AgentEvalSummary
            {
                AgentName = agent.Name,
                Passed = false,
                TotalChecks = queriesList.Count,
                PassedChecks = 0,
                FailureReasons = [$"Evaluation exception: {ex.Message}"]
            };
        }
    }

    /// <summary>
    /// Evaluates a collection of agents against role-specific test queries and returns an aggregated <see cref="InterviewEvaluationReport"/>.
    /// </summary>
    public async Task<InterviewEvaluationReport> EvaluateAllAgentsAsync(
        IEnumerable<IAgent> agents,
        IDictionary<string, IEnumerable<string>> agentQueriesMap,
        CancellationToken cancellationToken = default)
    {
        var agentSummaries = new List<AgentEvalSummary>();

        foreach (var agent in agents)
        {
            if (agentQueriesMap.TryGetValue(agent.Name, out var queries))
            {
                var summary = await EvaluateAgentAsync(agent, queries, cancellationToken);
                agentSummaries.Add(summary);
            }
        }

        return new InterviewEvaluationReport
        {
            Timestamp = DateTimeOffset.UtcNow,
            AgentResults = agentSummaries
        };
    }
}
