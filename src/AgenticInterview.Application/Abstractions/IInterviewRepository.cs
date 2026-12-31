using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Interfaces;

namespace AgenticInterview.Application.Abstractions;

public interface IInterviewRepository : IRepository<InterviewSession>
{
    Task<Guid?> FindOwnerAsync(Guid sessionId, CancellationToken cancellationToken = default);

    /// <summary>The interview that was created by an earlier attempt of the same request.</summary>
    Task<Guid?> FindByRequestAsync(Guid userId, Guid requestId, CancellationToken cancellationToken = default);

    Task<InterviewDetails?> FindDetailsAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActiveInterviewDto>> ListActiveAsync(CancellationToken cancellationToken = default);

    /// <summary>The latest interviews of a user, newest first.</summary>
    Task<IReadOnlyList<InterviewSummaryDto>> ListRecentAsync(Guid userId, int limit, CancellationToken cancellationToken = default);

    /// <summary>What the user should practice according to recent interviews, newest first.</summary>
    Task<IReadOnlyList<string>> ListPracticeTopicsAsync(Guid userId, int limit, CancellationToken cancellationToken = default);

    /// <summary>Interviews that never ended although they were created before <paramref name="createdBefore"/>.</summary>
    Task<IReadOnlyList<InterviewSession>> ListStaleAsync(DateTimeOffset createdBefore, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InterviewSession>> ListCreatedBeforeAsync(
        DateTimeOffset createdBefore, int limit, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InterviewSession>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Marks interviews for deletion together with the resumes and job descriptions they were based on.</summary>
    Task RemoveAsync(IReadOnlyCollection<InterviewSession> sessions, CancellationToken cancellationToken = default);
}
