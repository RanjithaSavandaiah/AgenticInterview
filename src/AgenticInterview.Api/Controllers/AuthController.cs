using AgenticInterview.Api.Security;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Features.Users;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgenticInterview.Api.Controllers;

public sealed record DeleteAccountRequest(string Password);

[ApiController]
[Route("api/auth")]
public sealed class AuthController(ISender sender) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting(ApiSecurity.LoginRateLimit)]
    public async Task<ActionResult<UserDto>> Register(RegisterUserCommand command, CancellationToken cancellationToken) =>
        await SignInAsync(await sender.Send(command, cancellationToken));

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(ApiSecurity.LoginRateLimit)]
    public async Task<ActionResult<UserDto>> Login(LoginCommand command, CancellationToken cancellationToken) =>
        await SignInAsync(await sender.Send(command, cancellationToken));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    /// <summary>The signed-in user, or 204 for visitors, so that the public pages can ask without an error.</summary>
    [HttpGet("me")]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> Me(CancellationToken cancellationToken)
    {
        if (User.Identity is not { IsAuthenticated: true })
        {
            return NoContent();
        }

        var user = await sender.Send(new GetCurrentUserQuery(User.ToRequester().UserId), cancellationToken);
        return user is null ? NoContent() : user;
    }

    /// <summary>Deletes the account with all interviews. Asks for the password again.</summary>
    [HttpPost("delete-account")]
    [Authorize]
    [EnableRateLimiting(ApiSecurity.LoginRateLimit)]
    public async Task<IActionResult> DeleteAccount(DeleteAccountRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteAccountCommand(User.ToRequester().UserId, request.Password), cancellationToken);
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    private async Task<UserDto> SignInAsync(UserDto user)
    {
        await HttpContext.SignInAsync(ApiSecurity.CreatePrincipal(user), new AuthenticationProperties { IsPersistent = true });
        return user;
    }
}
