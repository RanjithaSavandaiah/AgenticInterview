using System.Collections.Concurrent;
using AgenticInterview.AgenticSystem.Blackboard;
using Microsoft.Extensions.AI;

namespace AgenticInterview.AgenticSystem.Demo;

/// <summary>Stands in for the language model. Everything around it, including tools and retries, is the real thing.</summary>
internal sealed class ScriptedModel(InterviewBrief brief, TimeSpan thinkingTime, TimeProvider clock) : IChatClient
{
    private static readonly ChatClientMetadata Metadata = new("demo", defaultModelId: "scripted-model");

    private readonly IReadOnlyDictionary<string, ChatMessage[]> _answers = DemoScript.CreateModelAnswers(brief);
    private readonly ConcurrentDictionary<string, int> _positions = new();

    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        await Task.Delay(thinkingTime, clock, cancellationToken);

        // Context providers may append their own instructions to those of the agent.
        var (agent, answers) = _answers.Single(entry => options!.Instructions!.StartsWith(entry.Key, StringComparison.Ordinal));
        var position = _positions.AddOrUpdate(agent, 0, (_, current) => current + 1);
        return new ChatResponse(answers[position]) { ModelId = Metadata.DefaultModelId };
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("The agents do not stream.");

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceType == typeof(ChatClientMetadata) ? Metadata : null;

    public void Dispose()
    {
    }
}
