using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using MediatR;

namespace AgenticInterview.Application.Features.Users;

public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<UserDto?>;

public sealed class GetCurrentUserHandler(IUserRepository users, TimeProvider clock)
    : IRequestHandler<GetCurrentUserQuery, UserDto?>
{
    public async Task<UserDto?> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken);
        return user is null ? null : UserDto.From(user, clock.GetUtcNow());
    }
}
