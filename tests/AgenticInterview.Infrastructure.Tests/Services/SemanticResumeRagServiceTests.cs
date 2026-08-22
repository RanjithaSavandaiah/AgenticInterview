using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using AgenticInterview.Infrastructure.RetrievalAugmentedGeneration;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.VectorData;
using Moq;

namespace AgenticInterview.Infrastructure.Tests.Services;

/// <summary>
/// Unit tests for the semantic <see cref="ResumeRagService"/>.
/// Uses mocked <see cref="IEmbeddingGenerator{String, Embedding}"/> and a
/// fake <see cref="VectorStoreCollection{String, ResumeChunkRecord}"/> to verify
/// ingestion and search behavior without requiring real AI or database infrastructure.
/// </summary>
public class SemanticResumeRagServiceTests
{
    private readonly FakeVectorStoreCollection _fakeCollection;
    private readonly Mock<IEmbeddingGenerator<string, Embedding<float>>> _embeddingGeneratorMock;
    private readonly ILogger<ResumeRagService> _logger;
    private readonly ResumeRagService _service;

    // A fixed 768-dimension embedding for testing
    private static ReadOnlyMemory<float> FakeEmbedding => new float[768];

    public SemanticResumeRagServiceTests()
    {
        _fakeCollection = new FakeVectorStoreCollection();
        _embeddingGeneratorMock = new Mock<IEmbeddingGenerator<string, Embedding<float>>>();
        _logger = NullLogger<ResumeRagService>.Instance;

        _service = new ResumeRagService(
            _fakeCollection,
            _embeddingGeneratorMock.Object,
            _logger);
    }

    #region Ingestion Tests

    [Fact]
    public async Task IngestResumeAsync_WithValidText_GeneratesEmbeddingsAndUpserts()
    {
        // Arrange
        var candidateId = "candidate-1";
        var resumeText = "Worked at Microsoft for 5 years on distributed systems\n" +
                         "Led a team of 10 engineers building cloud infrastructure\n" +
                         "Expert in C# and dotnet ecosystem";

        SetupBatchEmbeddingGeneration(3);

        // Act
        await _service.IngestResumeAsync(candidateId, resumeText);

        // Assert — embeddings were generated for all 3 chunks
        _embeddingGeneratorMock.Verify(
            generator => generator.GenerateAsync(
                It.Is<IEnumerable<string>>(chunks => chunks.Count() == 3),
                It.IsAny<EmbeddingGenerationOptions?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        // Assert — 3 records were upserted into the collection
        Assert.Equal(3, _fakeCollection.UpsertedRecords.Count);
    }

    [Fact]
    public async Task IngestResumeAsync_WithEmptyText_DoesNothing()
    {
        // Act
        await _service.IngestResumeAsync("candidate-1", "");
        await _service.IngestResumeAsync("candidate-1", "   ");
        await _service.IngestResumeAsync("candidate-1", null!);

        // Assert — no embeddings generated, no upserts
        _embeddingGeneratorMock.Verify(
            generator => generator.GenerateAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<EmbeddingGenerationOptions?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        Assert.Empty(_fakeCollection.UpsertedRecords);
    }

    [Fact]
    public async Task IngestResumeAsync_WithShortChunksOnly_DoesNothing()
    {
        // All chunks are <= 20 chars after splitting, so nothing to ingest
        var resumeText = "Short.\nTiny.\nSmall.";

        // Act
        await _service.IngestResumeAsync("candidate-1", resumeText);

        // Assert
        _embeddingGeneratorMock.Verify(
            generator => generator.GenerateAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<EmbeddingGenerationOptions?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task IngestResumeAsync_CreatesCollectionOnFirstCall()
    {
        // Arrange
        var resumeText = "This is a long enough chunk to pass the 20 char minimum filter";
        SetupBatchEmbeddingGeneration(1);

        // Act
        await _service.IngestResumeAsync("candidate-1", resumeText);

        // Assert — collection was created
        Assert.True(_fakeCollection.CollectionCreated);
    }

    [Fact]
    public async Task IngestResumeAsync_UpsertRecordHasCorrectId()
    {
        // Arrange
        var candidateId = "test-candidate";
        var resumeText = "This is a sufficiently long chunk for testing purposes";
        SetupBatchEmbeddingGeneration(1);

        // Act
        await _service.IngestResumeAsync(candidateId, resumeText);

        // Assert
        Assert.Single(_fakeCollection.UpsertedRecords);
        var record = _fakeCollection.UpsertedRecords[0];
        Assert.Equal("test-candidate_0", record.Id);
        Assert.Equal("test-candidate", record.CandidateId);
    }

    #endregion

    #region Search Tests

    [Fact]
    public async Task SearchCandidateExperienceAsync_WithEmptyQuery_ReturnsEmpty()
    {
        // Act
        var results = await _service.SearchCandidateExperienceAsync("candidate-1", "");

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchCandidateExperienceAsync_WithValidQuery_GeneratesQueryEmbeddingAndSearches()
    {
        // Arrange
        var query = "distributed systems experience";
        SetupSingleEmbeddingGeneration();
        _fakeCollection.SearchResults = [
            new VectorSearchResult<ResumeChunkRecord>(
                new ResumeChunkRecord { Id = "c1_0", CandidateId = "candidate-1", Text = "Worked on distributed systems", Embedding = FakeEmbedding },
                0.9)
        ];

        // Act
        var results = await _service.SearchCandidateExperienceAsync("candidate-1", query);

        // Assert
        Assert.Single(results);
        Assert.Equal("Worked on distributed systems", results.First());

        // Verify query embedding was generated (via the extension method which calls the interface)
        _embeddingGeneratorMock.Verify(
            generator => generator.GenerateAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<EmbeddingGenerationOptions?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task SearchAllAsync_WithEmptyQuery_ReturnsEmpty()
    {
        // Act
        var results = await _service.SearchAllAsync("");

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAllAsync_WithValidQuery_ReturnsResultsWithScores()
    {
        // Arrange
        var query = "cloud infrastructure";
        SetupSingleEmbeddingGeneration();
        _fakeCollection.SearchResults = [
            new VectorSearchResult<ResumeChunkRecord>(
                new ResumeChunkRecord { Id = "c1_0", CandidateId = "candidate-1", Text = "Built cloud infrastructure", Embedding = FakeEmbedding },
                0.95),
            new VectorSearchResult<ResumeChunkRecord>(
                new ResumeChunkRecord { Id = "c2_0", CandidateId = "candidate-2", Text = "AWS cloud services expert", Embedding = FakeEmbedding },
                0.80),
        ];

        // Act
        var results = (await _service.SearchAllAsync(query)).ToList();

        // Assert
        Assert.Equal(2, results.Count);
        Assert.Equal("candidate-1", results[0].CandidateId);
        Assert.Equal("Built cloud infrastructure", results[0].Text);
        Assert.Equal(0.95, results[0].Score);
        Assert.Equal("candidate-2", results[1].CandidateId);
        Assert.Equal(0.80, results[1].Score);
    }

    [Fact]
    public async Task SearchAllAsync_WithNoResults_ReturnsEmpty()
    {
        // Arrange
        SetupSingleEmbeddingGeneration();
        _fakeCollection.SearchResults = [];

        // Act
        var results = (await _service.SearchAllAsync("completely unrelated query")).ToList();

        // Assert
        Assert.Empty(results);
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Sets up the embedding generator mock to return fake embeddings for a batch of N strings.
    /// </summary>
    private void SetupBatchEmbeddingGeneration(int count)
    {
        var embeddings = Enumerable.Range(0, count)
            .Select(_index => new Embedding<float>(FakeEmbedding))
            .ToList();

        _embeddingGeneratorMock
            .Setup(generator => generator.GenerateAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<EmbeddingGenerationOptions?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GeneratedEmbeddings<Embedding<float>>(embeddings));
    }

    /// <summary>
    /// Sets up the embedding generator mock to return a single fake embedding for a query string.
    /// The single-value GenerateAsync extension method internally calls the batch interface method.
    /// </summary>
    private void SetupSingleEmbeddingGeneration()
    {
        _embeddingGeneratorMock
            .Setup(generator => generator.GenerateAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<EmbeddingGenerationOptions?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GeneratedEmbeddings<Embedding<float>>([new Embedding<float>(FakeEmbedding)]));
    }

    #endregion

    #region Fake VectorStoreCollection

    /// <summary>
    /// A minimal fake implementation of <see cref="VectorStoreCollection{TKey, TRecord}"/> for unit testing.
    /// Tracks upserted records and returns pre-configured search results.
    /// </summary>
    private sealed class FakeVectorStoreCollection : VectorStoreCollection<string, ResumeChunkRecord>
    {
        public List<ResumeChunkRecord> UpsertedRecords { get; } = [];
        public List<VectorSearchResult<ResumeChunkRecord>> SearchResults { get; set; } = [];
        public bool CollectionCreated { get; private set; }

        public override string Name => "test_resume_chunks";

        public override Task<bool> CollectionExistsAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(CollectionCreated);

        public override Task EnsureCollectionExistsAsync(CancellationToken cancellationToken = default)
        {
            CollectionCreated = true;
            return Task.CompletedTask;
        }

        public override Task EnsureCollectionDeletedAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public override Task<ResumeChunkRecord?> GetAsync(string key, RecordRetrievalOptions? options = null, CancellationToken cancellationToken = default)
            => Task.FromResult(UpsertedRecords.FirstOrDefault(record => record.Id == key));

        public override IAsyncEnumerable<ResumeChunkRecord> GetAsync(IEnumerable<string> keys, RecordRetrievalOptions? options = null, CancellationToken cancellationToken = default)
            => UpsertedRecords.Where(record => keys.Contains(record.Id)).ToAsyncEnumerable();

        public override IAsyncEnumerable<ResumeChunkRecord> GetAsync(Expression<Func<ResumeChunkRecord, bool>> filter, int top, FilteredRecordRetrievalOptions<ResumeChunkRecord>? options = null, CancellationToken cancellationToken = default)
            => UpsertedRecords.Where(filter.Compile()).Take(top).ToAsyncEnumerable();

        public override Task<string> UpsertAsync(ResumeChunkRecord record, CancellationToken cancellationToken = default)
        {
            UpsertedRecords.Add(record);
            return Task.FromResult(record.Id);
        }

        public override Task UpsertAsync(IEnumerable<ResumeChunkRecord> records, CancellationToken cancellationToken = default)
        {
            UpsertedRecords.AddRange(records);
            return Task.CompletedTask;
        }

        public override Task DeleteAsync(string key, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public override Task DeleteAsync(IEnumerable<string> keys, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public override IAsyncEnumerable<VectorSearchResult<ResumeChunkRecord>> SearchAsync<TVector>(
            TVector vector,
            int top,
            VectorSearchOptions<ResumeChunkRecord>? options = null,
            CancellationToken cancellationToken = default)
        {
            return SearchResults.Take(top).ToAsyncEnumerable();
        }

        public override object? GetService(Type serviceType, object? serviceKey = null) => null;
    }

    #endregion
}
