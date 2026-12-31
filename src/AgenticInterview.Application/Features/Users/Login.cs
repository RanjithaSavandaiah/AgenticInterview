using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Exceptions;
using FluentValidation;
using MediatR;

namespace AgenticInterview.Application.Features.Users;

public sealed record LoginCommand(string Email, string Password) : IRequest<UserDto>;

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(command => command.Email).NotEmpty().MaximumLength(256);
        RuleFor(command => command.Password).NotEmpty().MaximumLength(72);
    }
}

public sealed class LoginHandler(IUserRepository users, IPasswordHasher passwordHasher, TimeProvider clock)
    : IRequestHandler<LoginCommand, UserDto>
{
    public async Task<UserDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(EmailAddress.Normalize(request.Email), cancellationToken);
        var passwordMatches = passwordHasher.Verify(request.Password, user?.PasswordHash);

        return user is not null && passwordMatches
            ? UserDto.From(user, clock.GetUtcNow())
            : throw new InvalidCredentialsException();
    }
}
