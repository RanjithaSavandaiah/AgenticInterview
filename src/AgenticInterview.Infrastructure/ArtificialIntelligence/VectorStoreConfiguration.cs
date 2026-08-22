using CommunityToolkit.VectorData.SqliteVec;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.VectorData;
using AgenticInterview.Infrastructure.RetrievalAugmentedGeneration;

namespace AgenticInterview.Infrastructure.ArtificialIntelligence;

/// <summary>
/// Registers the SQLite-based vector store using the sqlite-vec extension.
/// Provides persistent, local vector storage for semantic search without requiring
/// an external vector database service.
/// </summary>
public static class VectorStoreConfiguration
{
    public static IServiceCollection AddVectorStore(this IServiceCollection services, string connectionString)
    {
        // Register the SqliteVectorStore as VectorStore
        services.AddSqliteVectorStore(serviceProvider => connectionString);

        // Register the specific resume chunks collection
        services.AddSingleton<VectorStoreCollection<string, ResumeChunkRecord>>(serviceProvider =>
        {
            var vectorStore = serviceProvider.GetRequiredService<VectorStore>();
            return vectorStore.GetCollection<string, ResumeChunkRecord>("resume_chunks");
        });

        return services;
    }
}
