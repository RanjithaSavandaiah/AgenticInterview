namespace AgenticInterview.Application.Abstractions;

/// <summary>Semantic search over a resume. Every operation is scoped to a single candidate.</summary>
public interface IResumeSearch
{
    /// <summary>Service key of a variant that needs no embedding model. It compares words instead of meaning.</summary>
    const string WithoutModel = "without-model";

    Task IndexAsync(Guid candidateId, string resumeText, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> SearchAsync(Guid candidateId, string query, CancellationToken cancellationToken = default);

    Task RemoveAsync(Guid candidateId, CancellationToken cancellationToken = default);
}
