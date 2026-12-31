using AgenticInterview.AgenticSystem.Guardrails;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace AgenticInterview.AgenticSystem.Agents;

/// <summary>
/// Runs an agent so that its failure never ends the interview: callers get <c>null</c> and carry on with
/// a fallback.
/// </summary>
public sealed partial class AgentRunner(ILogger<AgentRunner> logger)
{
    /// <param name="cue">Added to the instructions of the agent for this answer only.</param>
    public async Task<string?> AskAsync(
        AIAgent agent, IEnumerable<ChatMessage> messages, CancellationToken cancellationToken, string? cue = null)
    {
        try
        {
            var options = cue is null ? null : new ChatClientAgentRunOptions(new ChatOptions { Instructions = cue });
            var response = await agent.RunAsync(messages, options: options, cancellationToken: cancellationToken);
            switch (AgentOutputGuard.Check(response.Text))
            {
                case AcceptedOutput accepted:
                    return accepted.Text;
                case RejectedOutput rejected:
                    LogRejected(agent.Name, rejected.Reason);
                    break;
            }
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            LogFailed(exception, agent.Name);
        }

        return null;
    }

    public async Task<T?> AskAsync<T>(AIAgent agent, IEnumerable<ChatMessage> messages, CancellationToken cancellationToken)
        where T : class
    {
        try
        {
            var response = await agent.RunAsync<T>(messages, cancellationToken: cancellationToken);
            return response.Result;
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            LogFailed(exception, agent.Name);
            return null;
        }
    }

    [LoggerMessage(LogLevel.Warning, "Output of agent {Agent} was rejected: {Reason}")]
    private partial void LogRejected(string? agent, string reason);

    [LoggerMessage(LogLevel.Error, "Agent {Agent} failed")]
    private partial void LogFailed(Exception exception, string? agent);
}
