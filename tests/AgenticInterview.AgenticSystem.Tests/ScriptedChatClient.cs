using System.Collections.Concurrent;
using AgenticInterview.AgenticSystem.Agents;
using Microsoft.Extensions.AI;

namespace AgenticInterview.AgenticSystem.Tests;

internal sealed record ModelCall(IReadOnlyList<ChatMessage> Messages, ChatOptions Options)
{
    public string Instructions => Options.Instructions ?? string.Empty;
}

/// <summary>A model whose answers are defined per agent.</summary>
internal sealed class ScriptedChatClient : IChatClient
{
    private readonly ConcurrentDictionary<string, Func<ModelCall, ChatMessage>> _scripts = new();
    private readonly ConcurrentQueue<(string Agent, ModelCall Call)> _calls = new();

    public ScriptedChatClient()
    {
        On(AgentCatalog.TechnicalInterviewer, "How does garbage collection work?");
        On(AgentCatalog.BehavioralInterviewer, "Can you tell me about a conflict?");
        On(AgentCatalog.Moderator, "Thank you and goodbye.");
        On(AgentCatalog.CodeReviewer, "The loop is off by one.");
        On(AgentCatalog.Observer, "Speaks clearly.");
        On(AgentCatalog.Proctor, "The candidate briefly left the window.");
        On(AgentCatalog.FactChecker, """{ "hasFindings": false, "finding": null }""");
        On(AgentCatalog.Evaluator, """{ "technicalScore": 90, "behavioralScore": 70, "recommendation": "Hire." }""");
    }

    public void On(AgentCard agent, string answer) => On(agent, _ => answer);

    public void On(AgentCard agent, Func<ModelCall, string> answer) =>
        On(agent, call => new ChatMessage(ChatRole.Assistant, answer(call)));

    public void On(AgentCard agent, Func<ModelCall, ChatMessage> answer) => _scripts[agent.Id] = answer;

    public IReadOnlyList<ModelCall> CallsTo(AgentCard agent) =>
        [.. _calls.Where(call => call.Agent == agent.Id).Select(call => call.Call)];

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var call = new ModelCall([.. messages], options!);
        var agent = Identify(call.Instructions);
        _calls.Enqueue((agent.Id, call));
        return Task.FromResult(new ChatResponse(_scripts[agent.Id](call)));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("The agents do not stream.");

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose()
    {
    }

    private static AgentCard Identify(string instructions) => instructions switch
    {
        _ when instructions.Contains("the technical interviewer for the role") => AgentCatalog.TechnicalInterviewer,
        _ when instructions.Contains("the behavioral interviewer for the role") => AgentCatalog.BehavioralInterviewer,
        _ when instructions.Contains("You moderate") => AgentCatalog.Moderator,
        _ when instructions.Contains("reviewing code") => AgentCatalog.CodeReviewer,
        _ when instructions.Contains("clearly wrong") => AgentCatalog.FactChecker,
        _ when instructions.Contains("You support the recruiter") => AgentCatalog.Observer,
        _ when instructions.Contains("proctoring incidents") => AgentCatalog.Proctor,
        _ => AgentCatalog.Evaluator
    };
}
