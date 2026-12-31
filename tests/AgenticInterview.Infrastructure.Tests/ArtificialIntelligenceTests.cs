using AgenticInterview.Infrastructure.ArtificialIntelligence;
using AgenticInterview.Infrastructure.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AgenticInterview.Infrastructure.Tests;

public sealed class ArtificialIntelligenceTests : IDisposable
{
    private static readonly ChatMessage[] Hello = [new(ChatRole.User, "Hello")];

    private readonly FakeProvider _primary = new("primary");
    private readonly FakeProvider _secondary = new("secondary");
    private readonly FallbackChatClient _client;

    public ArtificialIntelligenceTests() => _client = new(_primary, _secondary, NullLogger<FallbackChatClient>.Instance);

    [Fact]
    public async Task The_primary_provider_is_preferred()
    {
        Assert.Equal("primary", (await _client.GetResponseAsync(Hello)).Text);
        Assert.Equal("primary-1 primary-2", await StreamAsync());
        Assert.Equal(0, _secondary.Calls);
    }

    [Fact]
    public async Task The_second_provider_takes_over_with_the_same_messages()
    {
        _primary.FailAtUpdate = 0;

        Assert.Equal("secondary", (await _client.GetResponseAsync(OneShot())).Text);
        Assert.Equal("Hello", _secondary.LastMessages!.Single().Text);
        Assert.Equal("secondary-1 secondary-2", string.Join(' ', await _client.GetStreamingResponseAsync(OneShot()).ToListAsync()));

        static IEnumerable<ChatMessage> OneShot()
        {
            yield return Hello[0];
        }
    }

    [Fact]
    public async Task A_stream_that_has_started_is_not_restarted()
    {
        _primary.FailAtUpdate = 1;

        await Assert.ThrowsAsync<HttpRequestException>(StreamAsync);
        Assert.Equal(0, _secondary.Calls);
    }

    [Fact]
    public async Task Cancellation_does_not_trigger_the_fallback()
    {
        _primary.FailAtUpdate = 0;
        var cancelled = new CancellationToken(canceled: true);

        await Assert.ThrowsAsync<HttpRequestException>(() => _client.GetResponseAsync(Hello, cancellationToken: cancelled));
        await Assert.ThrowsAsync<HttpRequestException>(async () => await _client.GetStreamingResponseAsync(Hello, cancellationToken: cancelled).ToListAsync());
        Assert.Equal(0, _secondary.Calls);
    }

    [Fact]
    public void Disposing_releases_both_providers()
    {
        _client.Dispose();

        Assert.True(_primary.IsDisposed && _secondary.IsDisposed);
    }

    [Fact]
    public async Task The_offline_model_answers_every_kind_of_agent()
    {
        using var offline = AiServiceCollectionExtensions.CreateChatClient(new AiOptions { Mode = AiMode.Offline }, NullLoggerFactory.Instance);

        var question = await offline.GetResponseAsync(Hello, new ChatOptions { Instructions = "Always end with one question." });
        var structured = await offline.GetResponseAsync(Hello, new ChatOptions { ResponseFormat = ChatResponseFormat.Json });
        var statement = await offline.GetStreamingResponseAsync(Hello).ToListAsync();

        Assert.EndsWith("?", question.Text);
        Assert.Contains("technicalScore", structured.Text);
        Assert.DoesNotContain("?", string.Concat(statement));
        Assert.NotNull(offline.GetService<OfflineChatClient>());
        Assert.Null(offline.GetService(typeof(OfflineChatClient), "key"));
        Assert.Null(offline.GetService<FallbackChatClient>());
    }

    [Fact]
    public async Task Offline_embeddings_are_similar_for_shared_words()
    {
        using var generator = AiServiceCollectionExtensions.CreateEmbeddingGenerator(new AiOptions { Mode = AiMode.Offline });

        var vectors = await generator.GenerateAsync(["C# developer", "Senior C# developer", "pastry chef"]);

        Assert.True(Dot(0, 1) > Dot(0, 2));
        Assert.NotNull(generator.GetService(typeof(OfflineEmbeddingGenerator)));
        Assert.Null(generator.GetService(typeof(OfflineEmbeddingGenerator), "key"));
        Assert.Null(generator.GetService(typeof(FallbackChatClient)));

        float Dot(int a, int b) => vectors[a].Vector.ToArray().Zip(vectors[b].Vector.ToArray(), (x, y) => x * y).Sum();
    }

    [Fact]
    public void Online_providers_are_configured_from_the_options()
    {
        using var single = CreateOnline(groqKey: "");
        using var withFallback = CreateOnline(groqKey: "groq-key");
        using var embeddings = AiServiceCollectionExtensions.CreateEmbeddingGenerator(new AiOptions { GeminiApiKey = "key" });

        Assert.Equal("gemini-2.5-flash", single.GetService<ChatClientMetadata>()!.DefaultModelId);
        Assert.Null(single.GetService<FallbackChatClient>());
        Assert.NotNull(withFallback.GetService<FallbackChatClient>());
        Assert.Equal(ResumeChunk.Dimensions, embeddings.GetService<EmbeddingGeneratorMetadata>()!.DefaultModelDimensions);

        static IChatClient CreateOnline(string groqKey) => AiServiceCollectionExtensions.CreateChatClient(
            new AiOptions { GeminiApiKey = "key", GroqApiKey = groqKey }, NullLoggerFactory.Instance);
    }

    [Fact]
    public async Task A_missing_api_key_is_reported_with_the_setting_to_fix()
    {
        await using var host = await TestHost.StartAsync(new() { ["AI:Mode"] = "Online" });

        var exception = Assert.Throws<OptionsValidationException>(() => host.Services.GetRequiredService<IOptions<AiOptions>>().Value);
        Assert.Contains("AI:GeminiApiKey", exception.Message);
    }

    [Fact]
    public async Task The_configured_services_can_be_resolved()
    {
        await using var host = await TestHost.StartAsync();

        Assert.NotNull(host.Services.GetRequiredService<IChatClient>());
        Assert.NotNull(host.Services.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>());
    }

    public void Dispose() => _client.Dispose();

    private async Task<string> StreamAsync() => string.Join(' ', await _client.GetStreamingResponseAsync(Hello).ToListAsync());

    private sealed class FakeProvider(string name) : IChatClient
    {
        public int? FailAtUpdate { get; set; }

        public int Calls { get; private set; }

        public bool IsDisposed { get; private set; }

        public IEnumerable<ChatMessage>? LastMessages { get; private set; }

        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options, CancellationToken cancellationToken)
        {
            Calls++;
            LastMessages = [.. messages];
            return FailAtUpdate is null
                ? Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, name)))
                : throw new HttpRequestException($"{name} is down");
        }

        public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options,
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
        {
            Calls++;
            for (var i = 0; i < 2; i++)
            {
                await Task.Yield();
                yield return i == FailAtUpdate
                    ? throw new HttpRequestException($"{name} is down")
                    : new ChatResponseUpdate(ChatRole.Assistant, $"{name}-{i + 1}");
            }
        }

        public object? GetService(Type serviceType, object? serviceKey) => null;

        public void Dispose() => IsDisposed = true;
    }
}
