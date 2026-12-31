using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using AgenticInterview.Api.Controllers;
using AgenticInterview.Api.Realtime;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AgenticInterview.Api.Tests;

/// <summary>The real application with a throwaway database and the offline model.</summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string Password = "correct horse battery";

    public static JsonSerializerOptions Json { get; } = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    protected string DataDirectory { get; } = Directory.CreateTempSubdirectory("interview-tests-").FullName;

    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder
        .UseEnvironment("Testing")
        .UseSetting("AI:Mode", "Offline")
        .UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={Path.Combine(DataDirectory, "app.db")}")
        .UseSetting("ConnectionStrings:VectorDbConnection", $"Data Source={Path.Combine(DataDirectory, "vectors.db")}")
        .UseSetting("Interview:TechnicalQuestions", "2")
        .UseSetting("Interview:BehavioralQuestions", "1")
        .UseSetting("RateLimiting:RequestsPerMinute", "10000")
        .UseSetting("RateLimiting:LoginAttemptsPerMinute", "10000");

    public async Task<TestUser> SignUpAsync(string? email = null)
    {
        var http = CreateClient();
        email ??= $"{Guid.NewGuid():N}@example.com";
        var response = await http.PostAsJsonAsync("/api/auth/register", new { email, password = Password, displayName = "Ada Lovelace" });
        response.EnsureSuccessStatusCode();
        return new TestUser(this, http, (await response.Content.ReadFromJsonAsync<UserDto>(Json))!, CookieFrom(response));
    }

    public async Task<TestUser> SignUpRecruiterAsync()
    {
        var user = await SignUpAsync();
        await using (var scope = Services.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            (await context.Users.SingleAsync(candidate => candidate.Id == user.Profile.Id)).AssignRole(UserRole.Recruiter);
            await context.SaveChangesAsync();
        }

        // The role is part of the session cookie, so it takes effect with the next sign-in.
        var response = await user.Http.PostAsJsonAsync("/api/auth/login", new { user.Profile.Email, password = Password });
        response.EnsureSuccessStatusCode();
        return user with { Cookie = CookieFrom(response) };
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing || !Directory.Exists(DataDirectory))
        {
            return;
        }

        SqliteConnection.ClearAllPools();
        try
        {
            Directory.Delete(DataDirectory, recursive: true);
        }
        catch (IOException)
        {
            // Windows may release the native database handles late; the operating system cleans up its temp folder.
        }
    }

    private static string CookieFrom(HttpResponseMessage response) =>
        response.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
}

public sealed record TestUser(ApiFactory Factory, HttpClient Http, UserDto Profile, string Cookie)
{
    public static MultipartFormDataContent InterviewForm(
        string resumeName = "resume.txt", string resume = "Ten years of C# and distributed systems.", string job = "Senior .NET developer") => new()
        {
            { TextFile(resume), "resume", resumeName },
            { TextFile(job), "jobDescription", "Senior Developer.txt" }
        };

    public async Task<Guid> StartInterviewAsync()
    {
        var response = await Http.PostAsync("/api/interviews", InterviewForm());
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<StartInterviewResponse>(ApiFactory.Json))!.SessionId;
    }

    public async Task<InterviewStatusDto> GetStatusAsync(Guid sessionId) =>
        (await Http.GetFromJsonAsync<InterviewStatusDto>($"/api/interviews/{sessionId}", ApiFactory.Json))!;

    public async Task<HubConnection> ConnectAsync()
    {
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(Factory.Server.BaseAddress, InterviewHub.Route), options =>
            {
                options.HttpMessageHandlerFactory = _ => Factory.Server.CreateHandler();
                options.Transports = Microsoft.AspNetCore.Http.Connections.HttpTransportType.LongPolling;
                options.Headers["Cookie"] = Cookie;
            })
            .AddJsonProtocol(options => options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
            .Build();
        await connection.StartAsync();
        return connection;
    }

    private static ByteArrayContent TextFile(string content) =>
        new(Encoding.UTF8.GetBytes(content)) { Headers = { ContentType = new MediaTypeHeaderValue("text/plain") } };
}
