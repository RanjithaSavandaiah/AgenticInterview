using AgenticInterview.Application.Abstractions;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;

namespace AgenticInterview.Infrastructure.ArtificialIntelligence;

internal sealed class ResumeChunk
{
    public const int Dimensions = 768;

    [VectorStoreKey]
    public string Id { get; set; } = string.Empty;

    [VectorStoreData(IsIndexed = true)]
    public string CandidateId { get; set; } = string.Empty;

    [VectorStoreData]
    public string Text { get; set; } = string.Empty;

    [VectorStoreVector(Dimensions, DistanceFunction = DistanceFunction.CosineDistance)]
    public ReadOnlyMemory<float> Embedding { get; set; }
}

internal sealed class ResumeSearch(
    VectorStoreCollection<string, ResumeChunk> chunks,
    IEmbeddingGenerator<string, Embedding<float>> embeddings) : IResumeSearch
{
    private const int TargetChunkLength = 400;
    private const int EmbeddingBatchSize = 100;
    private const int MaxChunks = 500;
    private const int ResultCount = 4;

    public async Task IndexAsync(Guid candidateId, string resumeText, CancellationToken cancellationToken = default)
    {
        await chunks.EnsureCollectionExistsAsync(cancellationToken);

        var owner = candidateId.ToString();
        var texts = Split(resumeText).Take(MaxChunks).ToList();
        var position = 0;
        foreach (var batch in texts.Chunk(EmbeddingBatchSize))
        {
            var vectors = await embeddings.GenerateAsync(batch, cancellationToken: cancellationToken);
            var records = batch.Zip(vectors, (text, vector) => new ResumeChunk
            {
                Id = $"{owner}:{position++}",
                CandidateId = owner,
                Text = text,
                Embedding = vector.Vector
            }).ToList();
            await chunks.UpsertAsync(records, cancellationToken);
        }
    }

    public async Task<IReadOnlyList<string>> SearchAsync(Guid candidateId, string query, CancellationToken cancellationToken = default)
    {
        await chunks.EnsureCollectionExistsAsync(cancellationToken);

        var owner = candidateId.ToString();
        var vector = await embeddings.GenerateVectorAsync(query, cancellationToken: cancellationToken);
        var options = new VectorSearchOptions<ResumeChunk> { Filter = chunk => chunk.CandidateId == owner };

        var passages = new List<string>(ResultCount);
        await foreach (var result in chunks.SearchAsync(vector, ResultCount, options, cancellationToken))
        {
            passages.Add(result.Record.Text);
        }

        return passages;
    }

    public async Task RemoveAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        await chunks.EnsureCollectionExistsAsync(cancellationToken);

        var owner = candidateId.ToString();
        var ids = new List<string>();
        await foreach (var chunk in chunks.GetAsync(chunk => chunk.CandidateId == owner, MaxChunks, cancellationToken: cancellationToken))
        {
            ids.Add(chunk.Id);
        }

        if (ids.Count > 0)
        {
            await chunks.DeleteAsync(ids, cancellationToken);
        }
    }

    /// <summary>Groups consecutive lines, so a heading stays together with the text below it.</summary>
    internal static IEnumerable<string> Split(string text)
    {
        var chunk = string.Empty;
        foreach (var line in text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .SelectMany(line => line.Chunk(TargetChunkLength).Select(part => new string(part))))
        {
            if (chunk.Length > 0 && chunk.Length + line.Length > TargetChunkLength)
            {
                yield return chunk;
                chunk = string.Empty;
            }

            chunk = chunk.Length == 0 ? line : $"{chunk}\n{line}";
        }

        if (chunk.Length > 0)
        {
            yield return chunk;
        }
    }
}
