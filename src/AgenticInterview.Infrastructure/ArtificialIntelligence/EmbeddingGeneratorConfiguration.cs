using System;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

namespace AgenticInterview.Infrastructure.ArtificialIntelligence;

/// <summary>
/// Registers the <see cref="IEmbeddingGenerator{String, Embedding}"/> for semantic vector operations.
/// Uses Gemini's gemini-embedding-001 model via the OpenAI-compatible endpoint (free tier, 768 dimensions).
/// </summary>
public static class EmbeddingGeneratorConfiguration
{
    public static IServiceCollection AddAiEmbeddingGenerators(this IServiceCollection services, string geminiApiKey)
    {
        if (string.IsNullOrEmpty(geminiApiKey))
            throw new InvalidOperationException("Gemini API Key is required for embedding generation.");

        services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(serviceProvider =>
        {
            var client = new OpenAI.OpenAIClient(
                new System.ClientModel.ApiKeyCredential(geminiApiKey),
                new OpenAI.OpenAIClientOptions
                {
                    Endpoint = new Uri("https://generativelanguage.googleapis.com/v1beta/openai/")
                });

            return client.GetEmbeddingClient("gemini-embedding-001").AsIEmbeddingGenerator();
        });

        return services;
    }
}
