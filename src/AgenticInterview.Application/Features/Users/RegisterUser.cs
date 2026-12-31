using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AgenticInterview.Application.Features.Users;

public sealed record RegisterUserCommand(string Email, string Password, string? DisplayName) : IRequest<UserDto>;

public sealed class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserValidator()
    {
        RuleFor(command => command.Email).NotEmpty().MaximumLength(256).EmailAddress();

        // BCrypt silently ignores everything after 72 bytes.
        RuleFor(command => command.Password).NotEmpty().MinimumLength(8).MaximumLength(72);
        RuleFor(command => command.DisplayName).MaximumLength(100);
    }
}

public sealed class RegisterUserHandler(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    TimeProvider clock) : IRequestHandler<RegisterUserCommand, UserDto>
{
    public async Task<UserDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var email = EmailAddress.Normalize(request.Email);
        if (await users.FindByEmailAsync(email, cancellationToken) is not null)
        {
            throw new ConflictException("An account with this email already exists.");
        }

        var displayName = string.IsNullOrWhiteSpace(request.DisplayName) ? email.Split('@')[0] : request.DisplayName.Trim();
        var now = clock.GetUtcNow();
        var user = new AppUser(email, displayName, passwordHasher.Hash(request.Password), now);

        users.Add(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return UserDto.From(user, now);
    }
}
