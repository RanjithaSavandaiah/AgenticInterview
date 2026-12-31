using System.Security.Claims;
using System.Threading.RateLimiting;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Features.Users;
using AgenticInterview.Application.Security;
using AgenticInterview.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;

namespace AgenticInterview.Api.Security;

public static class ApiSecurity
{
    public const string RecruiterPolicy = "Recruiter";
    public const string LoginRateLimit = "login";
    public const string DemoRateLimit = "demo";

    private static readonly TimeSpan SessionLifetime = TimeSpan.FromDays(7);
    private static readonly TimeSpan RevalidationInterval = TimeSpan.FromMinutes(5);

    public static IServiceCollection AddApiSecurity(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
        {
            options.Cookie.Name = "AgenticInterview.Auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.SecurePolicy = environment.IsProduction() ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
            options.ExpireTimeSpan = SessionLifetime;
            options.SlidingExpiration = true;

            options.Events.OnValidatePrincipal = RevalidateAsync;

            // This is an API: answer with a status code instead of redirecting to a login page.
            options.Events.OnRedirectToLogin = context => Reject(context, StatusCodes.Status401Unauthorized);
            options.Events.OnRedirectToAccessDenied = context => Reject(context, StatusCodes.Status403Forbidden);
        });

        // Closed by default: an endpoint has to opt out explicitly to be public.
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(RecruiterPolicy, policy => policy.RequireRole(nameof(UserRole.Recruiter)));

        services.AddDataProtection().SetApplicationName("AgenticInterview");

        return services.AddApiRateLimiting(configuration);
    }

    public static ClaimsPrincipal CreatePrincipal(UserDto user) => new(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.DisplayName),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        ],
        CookieAuthenticationDefaults.AuthenticationScheme));

    /// <summary>Only valid behind the authorization middleware, which guarantees that the claims exist.</summary>
    public static Requester ToRequester(this ClaimsPrincipal principal) => new(
        Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!),
        Enum.Parse<UserRole>(principal.FindFirstValue(ClaimTypes.Role)!));

    /// <summary>Applies role changes and deleted accounts to sessions that are already signed in.</summary>
    private static async Task RevalidateAsync(CookieValidatePrincipalContext context)
    {
        var services = context.HttpContext.RequestServices;
        if (services.GetRequiredService<TimeProvider>().GetUtcNow() - context.Properties.IssuedUtc < RevalidationInterval)
        {
            return;
        }

        var user = await services.GetRequiredService<ISender>().Send(
            new GetCurrentUserQuery(context.Principal!.ToRequester().UserId), context.HttpContext.RequestAborted);
        if (user is null)
        {
            context.RejectPrincipal();
            return;
        }

        context.ReplacePrincipal(CreatePrincipal(user));
        context.ShouldRenew = true;
    }

    private static IServiceCollection AddApiRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var requestsPerMinute = configuration.GetValue("RateLimiting:RequestsPerMinute", 200);
        var loginAttemptsPerMinute = configuration.GetValue("RateLimiting:LoginAttemptsPerMinute", 10);
        var demosPerMinute = configuration.GetValue("RateLimiting:DemosPerMinute", 10);

        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // One budget per user, or per address for anonymous callers, so nobody can use up everyone's.
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context => PerMinute(
                context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Address(context), requestsPerMinute));
            options.AddPolicy(LoginRateLimit, context => PerMinute(Address(context), loginAttemptsPerMinute));
            options.AddPolicy(DemoRateLimit, context => PerMinute(Address(context), demosPerMinute));
        });
    }

    private static RateLimitPartition<string> PerMinute(string partition, int permits) =>
        RateLimitPartition.GetSlidingWindowLimiter(partition, _ => new SlidingWindowRateLimiterOptions
        {
            PermitLimit = permits,
            Window = TimeSpan.FromMinutes(1),
            SegmentsPerWindow = 6
        });

    private static string Address(HttpContext context) => context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    private static Task Reject(RedirectContext<CookieAuthenticationOptions> context, int statusCode)
    {
        context.Response.StatusCode = statusCode;
        return Task.CompletedTask;
    }
}
