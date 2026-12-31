using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AgenticInterview.Application.Features.Users;

/// <summary>Deletes an account and everything that belongs to it.</summary>
/// <param name="Password">Asked for again, so that an unattended browser is not enough.</param>
public sealed record DeleteAccountCommand(Guid UserId, string Password) : IRequest;

public sealed class DeleteAccountValidator : AbstractValidator<DeleteAccountCommand>
{
    public DeleteAccountValidator() => RuleFor(command => command.Password).NotEmpty().MaximumLength(72);
}

public sealed class DeleteAccountHandler(
    IUserRepository users,
    IInterviewRepository interviews,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<DeleteAccountCommand>
{
    public async Task Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken);
        if (!passwordHasher.Verify(request.Password, user?.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        var sessions = await interviews.ListByUserAsync(request.UserId, cancellationToken);
        foreach (var session in sessions)
        {
            // Stops an interview that is still running in another tab.
            session.Terminate("The account was deleted.", clock.GetUtcNow());
        }

        await interviews.RemoveAsync(sessions, cancellationToken);
        users.Remove(user!);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
