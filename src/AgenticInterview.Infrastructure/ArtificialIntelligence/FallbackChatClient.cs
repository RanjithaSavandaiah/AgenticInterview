using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace AgenticInterview.Infrastructure.ArtificialIntelligence;

/// <summary>
/// Switches to a second provider when the first one fails. Retries and back-off for rate limits happen
/// inside each provider's SDK, so an error that arrives here is final for that provider.
/// </summary>
internal sealed partial class FallbackChatClient(IChatClient primary, IChatClient fallback, ILogger<FallbackChatClient> logger)
    : DelegatingChatClient(primary)
{
    private static readonly Meter Meter = new("AgenticInterview");
    private static readonly Counter<long> Fallbacks =
        Meter.CreateCounter<long>("ai.fallbacks", "{request}", "Requests answered by the fallback provider");

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        // Both providers have to see the same input, and it may be a one-shot sequence.
        var input = messages as IReadOnlyList<ChatMessage> ?? [.. messages];
        try
        {
            return await base.GetResponseAsync(input, options, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            ReportFallback(exception);
            return await fallback.GetResponseAsync(input, options, cancellationToken);
        }
    }

    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var input = messages as IReadOnlyList<ChatMessage> ?? [.. messages];
        await using var updates = base.GetStreamingResponseAsync(input, options, cancellationToken).GetAsyncEnumerator(cancellationToken);

        // Once the first update is out, a switch would repeat text, so only the start can fall back.
        bool hasUpdate;
        var useFallback = false;
        try
        {
            hasUpdate = await updates.MoveNextAsync();
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            ReportFallback(exception);
            hasUpdate = false;
            useFallback = true;
        }

        while (hasUpdate)
        {
            yield return updates.Current;
            hasUpdate = await updates.MoveNextAsync();
        }

        if (useFallback)
        {
            await foreach (var update in fallback.GetStreamingResponseAsync(input, options, cancellationToken))
            {
                yield return update;
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            fallback.Dispose();
        }

        base.Dispose(disposing);
    }

    private void ReportFallback(Exception exception)
    {
        Fallbacks.Add(1);
        LogFallback(exception);
    }

    [LoggerMessage(LogLevel.Warning, "The primary AI provider failed; using the fallback")]
    private partial void LogFallback(Exception exception);
}
