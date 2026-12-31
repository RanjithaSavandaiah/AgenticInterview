using System.Net;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AgenticInterview.Api.Tests;

public sealed class AuthTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Registering_signs_in_until_logout()
    {
        var user = await factory.SignUpAsync();

        var profile = await user.Http.GetFromJsonAsync<UserDto>("/api/auth/me", ApiFactory.Json);
        Assert.Equal(user.Profile, profile);
        Assert.Equal((UserRole.Candidate, SubscriptionTier.Free, 3), (profile!.Role, profile.Tier, profile.RemainingInterviewsToday));

        Assert.Equal(HttpStatusCode.NoContent, (await user.Http.PostAsync("/api/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await user.Http.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task The_session_cookie_is_hidden_from_scripts_and_other_sites()
    {
        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/auth/register", new { email = $"{Guid.NewGuid():N}@example.com", password = ApiFactory.Password });

        var cookie = response.Headers.GetValues("Set-Cookie").Single();
        Assert.Contains("httponly", cookie);
        Assert.Contains("samesite=strict", cookie);
    }

    [Fact]
    public async Task A_taken_email_is_a_conflict()
    {
        var user = await factory.SignUpAsync();

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/auth/register", new { user.Profile.Email, password = ApiFactory.Password });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Invalid_input_is_explained_per_field()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/auth/register", new { email = "nope", password = "short" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(["Email", "Password"], problem!.Errors.Keys.Order());
        Assert.Contains("at least 8", problem.Detail);
    }

    [Fact]
    public async Task A_failed_login_does_not_reveal_whether_the_account_exists()
    {
        var user = await factory.SignUpAsync();

        var wrongPassword = await LoginAsync(user.Profile.Email, "wrong password");
        var unknownAccount = await LoginAsync("nobody@example.com", "wrong password");

        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownAccount.StatusCode);
        Assert.Equal(await DetailAsync(wrongPassword), await DetailAsync(unknownAccount));
    }

    [Fact]
    public async Task An_account_can_be_deleted_with_its_password()
    {
        var user = await factory.SignUpAsync();
        await user.StartInterviewAsync();

        var refused = await user.Http.PostAsJsonAsync("/api/auth/delete-account", new { password = "wrong" });
        Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);

        var deleted = await user.Http.PostAsJsonAsync("/api/auth/delete-account", new { password = ApiFactory.Password });
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);

        var login = await user.Http.PostAsJsonAsync("/api/auth/login", new { user.Profile.Email, password = ApiFactory.Password });
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task A_deleted_account_counts_as_signed_out()
    {
        var user = await factory.SignUpAsync();
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Users
                .Where(candidate => candidate.Id == user.Profile.Id).ExecuteDeleteAsync();
        }

        Assert.Equal(HttpStatusCode.NoContent, (await user.Http.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Role_changes_and_deleted_accounts_reach_open_sessions()
    {
        var clock = new AdjustableClock();
        using var later = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(clock)));
        var http = later.CreateClient();
        var user = await factory.SignUpRecruiterAsync();
        (await http.PostAsJsonAsync("/api/auth/login", new { user.Profile.Email, password = ApiFactory.Password })).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, await GetDashboardAsync());

        await WithUsersAsync(async users => (await users.SingleAsync()).AssignRole(UserRole.Candidate));
        clock.Offset = TimeSpan.FromMinutes(6);
        Assert.Equal(HttpStatusCode.Forbidden, await GetDashboardAsync());

        await WithUsersAsync(users => users.ExecuteDeleteAsync());
        clock.Offset = TimeSpan.FromMinutes(12);
        Assert.Equal(HttpStatusCode.Unauthorized, await GetDashboardAsync());

        async Task<HttpStatusCode> GetDashboardAsync() => (await http.GetAsync("/api/interviews/active")).StatusCode;

        async Task WithUsersAsync(Func<IQueryable<AppUser>, Task> change)
        {
            await using var scope = factory.Services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await change(context.Users.Where(candidate => candidate.Id == user.Profile.Id));
            await context.SaveChangesAsync();
        }
    }

    [Fact]
    public async Task Password_guessing_is_slowed_down()
    {
        using var strict = factory.WithWebHostBuilder(builder => builder.UseSetting("RateLimiting:LoginAttemptsPerMinute", "2"));
        var http = strict.CreateClient();

        for (var i = 0; i < 2; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await TryAsync()).StatusCode);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, (await TryAsync()).StatusCode);

        Task<HttpResponseMessage> TryAsync() => http.PostAsJsonAsync("/api/auth/login", new { email = "ada@example.com", password = "guess" });
    }

    private sealed class AdjustableClock : TimeProvider
    {
        public TimeSpan Offset { get; set; }

        public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + Offset;
    }

    private Task<HttpResponseMessage> LoginAsync(string email, string password) =>
        factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { email, password });

    private static async Task<string?> DetailAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<ProblemDetails>())!.Detail;
}
