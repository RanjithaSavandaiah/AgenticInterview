using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.Security;
using MediatR;

namespace AgenticInterview.Application.PipelineBehaviors;

/// <summary>Single enforcement point for who may touch which interview.</summary>
public sealed class SessionAccessBehavior<TRequest, TResponse>(IInterviewRepository interviews)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is IRecruiterRequest { Requester.IsRecruiter: false })
        {
            throw new ForbiddenException("Only recruiters can perform this action.");
        }

        if (request is ISessionRequest { Requester.IsRecruiter: false } sessionRequest
            && await interviews.FindOwnerAsync(sessionRequest.SessionId, cancellationToken) != sessionRequest.Requester.UserId)
        {
            // Same answer for "missing" and "not yours", so session ids cannot be probed.
            throw new NotFoundException("Interview not found.");
        }

        return await next(cancellationToken);
    }
}
