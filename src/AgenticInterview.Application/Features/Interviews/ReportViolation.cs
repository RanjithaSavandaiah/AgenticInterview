using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Security;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AgenticInterview.Application.Features.Interviews;

public sealed record ReportViolationCommand(Guid SessionId, ProctoringViolationType Type, Requester Requester)
    : IRequest, ISessionRequest;

public sealed class ReportViolationValidator : AbstractValidator<ReportViolationCommand>
{
    public ReportViolationValidator() => RuleFor(command => command.Type).IsInEnum();
}

public sealed class ReportViolationHandler(IInterviewRepository interviews, IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<ReportViolationCommand>
{
    public async Task Handle(ReportViolationCommand request, CancellationToken cancellationToken)
    {
        var session = await interviews.GetRequiredAsync(request.SessionId, cancellationToken);
        session.RecordIncident(request.Type, clock.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
