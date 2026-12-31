using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Hosting;
using AgenticInterview.AgenticSystem.Realtime;
using AgenticInterview.Application.Features.Interviews;
using AgenticInterview.Domain.Enums;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace AgenticInterview.AgenticSystem.Workflows;

// These executors run next to the interviewer and only produce material for recruiters.

internal sealed class ObserverExecutor(
    AIAgent observer, InterviewBlackboard blackboard, InterviewBroadcaster broadcaster, AgentRunner runner)
    : Executor<InterviewTurn>("hr-observer")
{
    public override async ValueTask HandleAsync(
        InterviewTurn message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        if (await runner.AskAsync(observer, [blackboard.Snapshot().ToDocument()], cancellationToken) is { } summary)
        {
            await broadcaster.UpdateSummaryAsync(blackboard, summary, cancellationToken);
        }
    }
}

internal sealed class FactCheckExecutor(
    AIAgent factChecker, InterviewBlackboard blackboard, InterviewBroadcaster broadcaster, AgentRunner runner)
    : Executor<InterviewTurn>("fact-checker")
{
    public override async ValueTask HandleAsync(
        InterviewTurn message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        var result = await runner.AskAsync<FactCheck>(
            factChecker, [new ChatMessage(ChatRole.User, message.Reply.Answer)], cancellationToken);

        if (result is { HasFindings: true, Finding.Length: > 0 })
        {
            await broadcaster.PostAsync(blackboard, factChecker.Name!, result.Finding, TranscriptAudience.Recruiters, cancellationToken);
        }
    }
}

internal sealed class ProctorExecutor(
    AIAgent proctor, InterviewBlackboard blackboard, InterviewBroadcaster broadcaster, AgentRunner runner, ICommandSender sender)
    : Executor<InterviewTurn>("proctor")
{
    public override async ValueTask HandleAsync(
        InterviewTurn message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        var incidents = string.Join(", ", message.Incidents.Select(incident => incident.Type));
        ChatMessage[] prompt = [blackboard.Snapshot().ToDocument(), new(ChatRole.User, $"Incidents since the last answer: {incidents}")];

        if (await runner.AskAsync(proctor, prompt, cancellationToken) is { } analysis)
        {
            await sender.SendAsync(
                new ExplainIncidentsCommand(blackboard.SessionId, [.. message.Incidents.Select(incident => incident.Id)], analysis),
                cancellationToken);
            await broadcaster.PostAsync(blackboard, proctor.Name!, analysis, TranscriptAudience.Recruiters, cancellationToken);
        }
    }
}
