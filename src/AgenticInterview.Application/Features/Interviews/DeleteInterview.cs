using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.Security;
using AgenticInterview.Domain.Interfaces;
using MediatR;

namespace AgenticInterview.Application.Features.Interviews;

public sealed record DeleteInterviewCommand(Guid SessionId, Requester Requester) : IRequest, ISessionRequest;

public sealed class DeleteInterviewHandler(IInterviewRepository interviews, IUnitOfWork unitOfWork) : IRequestHandler<DeleteInterviewCommand>
{
    public async Task Handle(DeleteInterviewCommand request, CancellationToken cancellationToken)
    {
        var session = await interviews.GetRequiredAsync(request.SessionId, cancellationToken);
        if (!session.HasEnded)
        {
            throw new ConflictException("Please finish the interview before deleting it.");
        }

        await interviews.RemoveAsync([session], cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
