using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AgenticInterview.Application.Abstractions;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.VectorData;

namespace AgenticInterview.Infrastructure.RetrievalAugmentedGeneration;

/// <summary>
/// Semantic RAG service using vector embeddings for resume retrieval.
/// 
/// Replaces the Phase 1 TF-IDF/keyword service with true semantic search:
/// - <b>Ingestion</b>: Chunks resume text → generates embeddings via Gemini gemini-embedding-001 → upserts into SQLite vector store.
/// - <b>Search</b>: Generates a query embedding → performs cosine similarity search via sqlite-vec.
/// 
/// The agentic orchestration layer (MAF TextSearchProvider with OnDemandFunctionCalling)
/// is unchanged - agents still decide when/what to search via the search_candidate_resume tool.
/// </summary>
public class ResumeRagService : IResumeRagService
{
    private readonly VectorStoreCollection<string, ResumeChunkRecord> _collection;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly ILogger<ResumeRagService> _logger;
    private bool _collectionInitialized;

    public ResumeRagService(
        VectorStoreCollection<string, ResumeChunkRecord> collection,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        ILogger<ResumeRagService> logger)
    {
        _collection = collection;
        _embeddingGenerator = embeddingGenerator;
        _logger = logger;
    }

    /// <summary>
    /// Ensures the vector store collection exists before first use.
    /// Idempotent - safe to call multiple times.
    /// </summary>
    private async Task EnsureCollectionCreatedAsync(CancellationToken cancellationToken)
    {
        if (_collectionInitialized)
            return;

        await _collection.EnsureCollectionExistsAsync(cancellationToken);
        _collectionInitialized = true;
    }

    public async Task IngestResumeAsync(string candidateId, string resumeText, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(resumeText))
            return;

        await EnsureCollectionCreatedAsync(cancellationToken);

        // Chunk the resume into meaningful segments (sentences/paragraphs > 20 chars)
        var chunks = resumeText
            .Split(['\n', '\r', '.'], StringSplitOptions.RemoveEmptyEntries)
            .Where(chunk => chunk.Trim().Length > 20)
            .Select(chunk => chunk.Trim())
            .ToList();

        if (chunks.Count == 0)
            return;

        _logger.LogInformation(
            "Ingesting {ChunkCount} chunks for candidate {CandidateId}",
            chunks.Count, candidateId);

        // Generate embeddings for all chunks in a single batch call
        var embeddings = await _embeddingGenerator.GenerateAsync(chunks, cancellationToken: cancellationToken);

        // Upsert each chunk with its embedding into the vector store
        for (int i = 0; i < chunks.Count; i++)
        {
            var record = new ResumeChunkRecord
            {
                Id = $"{candidateId}_{i}",
                CandidateId = candidateId,
                Text = chunks[i],
                Embedding = embeddings[i].Vector
            };

            await _collection.UpsertAsync(record, cancellationToken);
        }

        _logger.LogInformation(
            "Successfully ingested {ChunkCount} chunks for candidate {CandidateId}",
            chunks.Count, candidateId);
    }

    public async Task<IEnumerable<string>> SearchCandidateExperienceAsync(string candidateId, string query, int topK = 3, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return [];

        await EnsureCollectionCreatedAsync(cancellationToken);

        // Generate embedding for the search query
        var queryEmbedding = await _embeddingGenerator.GenerateAsync(query, cancellationToken: cancellationToken);

        // Search with candidate filter for scoped results
        var searchOptions = new VectorSearchOptions<ResumeChunkRecord>
        {
            Filter = record => record.CandidateId == candidateId
        };

        var chunks = new List<string>();
        await foreach (var result in _collection.SearchAsync(queryEmbedding.Vector, topK, searchOptions, cancellationToken))
        {
            chunks.Add(result.Record.Text);
        }

        _logger.LogDebug(
            "SearchCandidateExperience for candidate {CandidateId} query '{Query}' returned {Count} results",
            candidateId, query, chunks.Count);

        return chunks;
    }

    public async Task<IEnumerable<(string CandidateId, string Text, double Score)>> SearchAllAsync(string query, int topK = 5, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return [];

        await EnsureCollectionCreatedAsync(cancellationToken);

        // Generate embedding for the search query
        var queryEmbedding = await _embeddingGenerator.GenerateAsync(query, cancellationToken: cancellationToken);

        // Search across all candidates (no filter)
        var output = new List<(string CandidateId, string Text, double Score)>();
        await foreach (var result in _collection.SearchAsync(queryEmbedding.Vector, topK, cancellationToken: cancellationToken))
        {
            output.Add((result.Record.CandidateId, result.Record.Text, result.Score ?? 0.0));
        }

        _logger.LogDebug(
            "SearchAll query '{Query}' returned {Count} results",
            query, output.Count);

        return output;
    }
}

