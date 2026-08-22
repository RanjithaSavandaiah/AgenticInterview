using System;
using System.Security.Claims;
using System.Threading.Tasks;
using AgenticInterview.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AgenticInterview.Api.Middleware;

/// <summary>
/// Middleware that enforces subscription-based interview limits.
/// Only intercepts interview-start endpoints - all other requests pass through.
/// Free-tier users are limited to <see cref="Domain.Entities.AppUser.FreeTierDailyLimit"/> interviews per day.
/// </summary>
public class SubscriptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SubscriptionMiddleware> _logger;

    public SubscriptionMiddleware(RequestDelegate next, ILogger<SubscriptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only gate the interview-start endpoint
        if (!IsInterviewStartRequest(context.Request))
        {
            await _next(context);
            return;
        }

        // Allow unauthenticated requests through (the auth filter will handle 401)
        var userId = context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
        {
            await _next(context);
            return;
        }

        // Check the user's subscription and daily limit
        using var scope = context.RequestServices.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var user = await db.Users.FindAsync(userGuid);

        if (user == null)
        {
            await _next(context);
            return;
        }

        if (!user.CanStartInterview())
        {
            _logger.LogWarning(
                "User {UserId} ({Email}) hit free-tier daily limit of {Limit} interviews.",
                user.Id, user.Email, Domain.Entities.AppUser.FreeTierDailyLimit);

            context.Response.StatusCode = StatusCodes.Status402PaymentRequired;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                Status = 402,
                Title = "Daily Interview Limit Reached",
                Detail = $"You've used all {Domain.Entities.AppUser.FreeTierDailyLimit} free interviews for today. Upgrade to Pro for unlimited interviews!",
                RemainingToday = 0,
                UpgradeUrl = "/pricing"
            });
            return;
        }

        await _next(context);
    }

    private static bool IsInterviewStartRequest(HttpRequest request)
    {
        return request.Method == HttpMethods.Post &&
               request.Path.StartsWithSegments("/api/setup/upload-and-start", StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>
/// Extension method to register the subscription middleware in the pipeline.
/// </summary>
public static class SubscriptionMiddlewareExtensions
{
    public static IApplicationBuilder UseSubscriptionLimits(this IApplicationBuilder app)
    {
        return app.UseMiddleware<SubscriptionMiddleware>();
    }
}
