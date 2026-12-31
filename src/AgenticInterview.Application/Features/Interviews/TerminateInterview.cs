using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Security;
using AgenticInterview.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AgenticInterview.Application.Features.Interviews;

public sealed record TerminateInterviewCommand(Guid SessionId, string Reason, Requester Requester)
    : IRequest, IRecruiterRequest;

public sealed class TerminateInterviewValidator : AbstractValidator<TerminateInterviewCommand>
{
    public TerminateInterviewValidator() => RuleFor(command => command.Reason).NotEmpty().MaximumLength(500);
}

public sealed class TerminateInterviewHandler(IInterviewRepository interviews, IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<TerminateInterviewCommand>
{
    public async Task Handle(TerminateInterviewCommand request, CancellationToken cancellationToken)
    {
        var session = await interviews.GetRequiredAsync(request.SessionId, cancellationToken);
        session.Terminate(request.Reason, clock.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
