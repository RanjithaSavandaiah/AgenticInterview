using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Domain.Entities;

namespace AgenticInterview.Application.Features.Interviews;

internal static class InterviewRepositoryExtensions
{
    public static async Task<InterviewSession> GetRequiredAsync(
        this IInterviewRepository interviews, Guid sessionId, CancellationToken cancellationToken) =>
        await interviews.GetByIdAsync(sessionId, cancellationToken) ?? throw new NotFoundException("Interview not found.");
}
