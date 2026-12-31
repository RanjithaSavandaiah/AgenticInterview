using System.ClientModel;
using System.ClientModel.Primitives;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Infrastructure.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.VectorData;
using OpenAI;

namespace AgenticInterview.Infrastructure.ArtificialIntelligence;

internal static class AiServiceCollectionExtensions
{
    private const string EmbeddingModel = "gemini-embedding-001";

    // Both providers offer OpenAI-compatible endpoints.
    private static readonly Uri GeminiEndpoint = new("https://generativelanguage.googleapis.com/v1beta/openai/");
    private static readonly Uri GroqEndpoint = new("https://api.groq.com/openai/v1/");

    public static IServiceCollection AddArtificialIntelligence(this IServiceCollection services)
    {
        services.AddOptions<AiOptions>()
            .BindConfiguration(AiOptions.SectionName)
            .ValidateDataAnnotations()
            .Validate<IHostEnvironment>(
                (options, environment) => options.Mode == AiMode.Online || !environment.IsProduction(),
                "The offline AI mode must not be used in production.")
            .ValidateOnStart();

        services.AddSingleton<IChatClient>(provider => CreateChatClient(
            provider.GetRequiredService<IOptions<AiOptions>>().Value, provider.GetRequiredService<ILoggerFactory>()));
        services.AddSingleton(provider => CreateEmbeddingGenerator(
            provider.GetRequiredService<IOptions<AiOptions>>().Value));

        services.AddSqliteVectorStore(provider => provider.GetRequiredService<IOptions<DatabaseOptions>>().Value.VectorDbConnection);
        services.AddSingleton(provider => provider.GetRequiredService<VectorStore>().GetCollection<string, ResumeChunk>("resume_chunks"));
        services.AddSingleton<IResumeSearch, ResumeSearch>();
        services.AddKeyedSingleton<IResumeSearch>(IResumeSearch.WithoutModel, (provider, _) => new ResumeSearch(
            provider.GetRequiredService<VectorStore>().GetCollection<string, ResumeChunk>("demo_chunks"), new OfflineEmbeddingGenerator()));
        return services;
    }

    // Function invocation and agent telemetry are added per agent by the Agent Framework.
    internal static IChatClient CreateChatClient(AiOptions options, ILoggerFactory loggerFactory) =>
        CreateProvider(options, loggerFactory)
            .AsBuilder()
            .UseOpenTelemetry(loggerFactory, "AgenticInterview")
            .UseLogging(loggerFactory)
            .Build();

    internal static IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGenerator(AiOptions options) =>
        options.Mode == AiMode.Offline
            ? new OfflineEmbeddingGenerator()
            : CreateClient(options.GeminiApiKey, GeminiEndpoint)
                .GetEmbeddingClient(EmbeddingModel)
                .AsIEmbeddingGenerator(ResumeChunk.Dimensions);

    private static IChatClient CreateProvider(AiOptions options, ILoggerFactory loggerFactory)
    {
        if (options.Mode == AiMode.Offline)
        {
            return new OfflineChatClient();
        }

        var gemini = CreateClient(options.GeminiApiKey, GeminiEndpoint).GetChatClient(options.GeminiModel).AsIChatClient();
        if (string.IsNullOrWhiteSpace(options.GroqApiKey))
        {
            return gemini;
        }

        var groq = CreateClient(options.GroqApiKey, GroqEndpoint).GetChatClient(options.GroqModel).AsIChatClient();
        return new FallbackChatClient(gemini, groq, loggerFactory.CreateLogger<FallbackChatClient>());
    }

    private static OpenAIClient CreateClient(string apiKey, Uri endpoint) => new(
        new ApiKeyCredential(apiKey),
        new OpenAIClientOptions
        {
            Endpoint = endpoint,
            NetworkTimeout = TimeSpan.FromSeconds(60),
            RetryPolicy = new ClientRetryPolicy(maxRetries: 2)
        });
}
