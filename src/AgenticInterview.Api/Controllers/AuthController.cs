using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Interfaces;
using AgenticInterview.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgenticInterview.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly Infrastructure.Persistence.ApplicationDbContext _db;

    public AuthController(Infrastructure.Persistence.ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Register a new user account.
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { Detail = "Email and password are required." });

        if (request.Password.Length < 6)
            return BadRequest(new { Detail = "Password must be at least 6 characters." });

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existingUser = await _db.Users.FirstOrDefaultAsync(user => user.Email == normalizedEmail);
        if (existingUser != null)
            return Conflict(new { Detail = "An account with this email already exists." });

        var user = new AppUser(
            email: normalizedEmail,
            displayName: !string.IsNullOrWhiteSpace(request.DisplayName) ? request.DisplayName.Trim() : normalizedEmail.Split('@')[0],
            passwordHash: PasswordHasher.HashPassword(request.Password)
        );

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Auto-login after registration
        await SignInUser(user);

        return Ok(new UserInfoResponse(user));
    }

    /// <summary>
    /// Log in with email and password. Sets an authentication cookie.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { Detail = "Email and password are required." });

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(userAccount => userAccount.Email == normalizedEmail);
        if (user == null)
            return Unauthorized(new { Detail = "No account found with this email. Please click 'Create one free' below to sign up." });

        if (!PasswordHasher.VerifyPassword(request.Password, user.PasswordHash))
            return Unauthorized(new { Detail = "Incorrect password. Please verify your password and try again." });

        await SignInUser(user);

        return Ok(new UserInfoResponse(user));
    }

    /// <summary>
    /// Log out the current user. Clears the authentication cookie.
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { Detail = "Logged out." });
    }

    /// <summary>
    /// Returns the current authenticated user's profile and subscription info.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null || !Guid.TryParse(userId, out var userGuid))
            return Unauthorized();

        var user = await _db.Users.FindAsync(userGuid);
        if (user == null)
            return Unauthorized();

        return Ok(new UserInfoResponse(user));
    }

    private async Task SignInUser(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.DisplayName),
            new("tier", user.Tier.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
            });
    }
}

public record RegisterRequest(string Email, string Password, string? DisplayName = null);
public record LoginRequest(string Email, string Password);

public class UserInfoResponse
{
    public Guid Id { get; }
    public string Email { get; }
    public string DisplayName { get; }
    public string Tier { get; }
    public bool ShowAds { get; }
    public int RemainingInterviewsToday { get; }

    public UserInfoResponse(AppUser user)
    {
        Id = user.Id;
        Email = user.Email;
        DisplayName = user.DisplayName;
        Tier = user.Tier.ToString();
        ShowAds = user.ShouldShowAds();
        RemainingInterviewsToday = user.RemainingInterviewsToday();
    }
}
