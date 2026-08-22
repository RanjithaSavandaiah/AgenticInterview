using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.AI;
using AgenticInterview.Infrastructure.Services;

namespace AgenticInterview.Infrastructure.ArtificialIntelligence;

public static class ChatClientConfiguration
{
    public static IServiceCollection AddAiChatClients(
        this IServiceCollection services, 
        string geminiApiKey, 
        string groqApiKey,
        string geminiModel = "gemini-2.5-flash",
        string groqModel = "openai/gpt-oss-120b")
    {
        services.AddScoped<IChatClient>(serviceProvider => 
        {
            var logger = serviceProvider.GetRequiredService<Microsoft.Extensions.Logging.ILogger<FallbackChatClient>>();
            var metrics = serviceProvider.GetRequiredService<AgenticInterview.Infrastructure.Observability.InterviewMetrics>();
            
            // Gemini via OpenAI compatible endpoint
            if (string.IsNullOrEmpty(geminiApiKey)) throw new InvalidOperationException("Gemini API Key missing");
            var geminiClient = new OpenAI.OpenAIClient(new System.ClientModel.ApiKeyCredential(geminiApiKey), new OpenAI.OpenAIClientOptions { Endpoint = new Uri("https://generativelanguage.googleapis.com/v1beta/openai/") })
                .GetChatClient(geminiModel);
            IChatClient primary = geminiClient.AsIChatClient();

            // Groq via OpenAI compatible endpoint
            if (string.IsNullOrEmpty(groqApiKey)) throw new InvalidOperationException("Groq API Key missing");
            var groqClient = new OpenAI.OpenAIClient(new System.ClientModel.ApiKeyCredential(groqApiKey), new OpenAI.OpenAIClientOptions { Endpoint = new Uri("https://api.groq.com/openai/v1/") })
                .GetChatClient(groqModel);
            IChatClient fallback = groqClient.AsIChatClient();

            // Layer 1 (innermost): Fallback - Gemini primary → Groq secondary
            IChatClient fallbackClient = new FallbackChatClient(primary, fallback, logger, metrics);

            // Layer 2: Response caching - deduplicates rapid retries (5-min TTL)
            var cache = serviceProvider.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>();
            var cacheLogger = serviceProvider.GetRequiredService<Microsoft.Extensions.Logging.ILogger<CachedChatClientDecorator>>();
            var cachedClient = new CachedChatClientDecorator(fallbackClient, cache, cacheLogger);
            
            var guardLogger = serviceProvider.GetService<Microsoft.Extensions.Logging.ILogger<AgenticInterview.Infrastructure.Security.AgentSecurityGuardMiddleware>>();

            // Layer 3+4+5+6 (outermost): ChatClientBuilder middleware pipeline
            //   Request → SecurityGuard → OpenTelemetry → Logging → FunctionInvocation → CachedClient → FallbackClient → LLM
            return new ChatClientBuilder(cachedClient)
                .Use(innerClient => new AgenticInterview.Infrastructure.Security.AgentSecurityGuardMiddleware(innerClient, guardLogger))
                .UseOpenTelemetry(
                    sourceName: "AgenticInterview.AI",
                    configure: otelOptions =>
                    {
                        // Emit detailed telemetry: model name, token counts, finish reason per call
                        otelOptions.EnableSensitiveData = false; // Don't log prompt/completion content in production
                    })
                .UseLogging(
                    configure: logOptions =>
                    {
                        // Structured logs for every LLM call: model, token usage, latency
                        logOptions.JsonSerializerOptions = new System.Text.Json.JsonSerializerOptions
                        {
                            WriteIndented = false
                        };
                    })
                .UseFunctionInvocation()
                .Build(serviceProvider);
        });

        return services;
    }
}
