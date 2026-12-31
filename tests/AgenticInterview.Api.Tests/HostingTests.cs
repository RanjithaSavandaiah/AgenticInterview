using System.Net;
using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.Api.Controllers;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AgenticInterview.Api.Tests;

public sealed class HostingTests(HostingTests.SiteFactory factory) : IClassFixture<HostingTests.SiteFactory>
{
    [Theory]
    [InlineData("/", "home", HttpStatusCode.OK)]
    [InlineData("/guides", "guides", HttpStatusCode.OK)]
    [InlineData("/guides/", "guides", HttpStatusCode.OK)]
    [InlineData("/start", "empty", HttpStatusCode.OK)]
    [InlineData("/interviews/some-id", "empty", HttpStatusCode.OK)]
    [InlineData("/guides/no-such-guide", "missing", HttpStatusCode.NotFound)]
    [InlineData("/apiary", "missing", HttpStatusCode.NotFound)]
    public async Task Pages_are_served_as_finished_html_and_never_cached(string path, string expected, HttpStatusCode status)
    {
        var response = await factory.CreateClient().GetAsync(path);

        Assert.Equal((status, expected), (response.StatusCode, await response.Content.ReadAsStringAsync()));
        Assert.Equal("text/html", response.Content.Headers.ContentType!.MediaType);
        Assert.True(response.Headers.CacheControl!.NoCache);
    }

    [Fact]
    public async Task Pages_that_have_not_changed_are_not_sent_again()
    {
        var http = factory.CreateClient();
        var modified = (await http.GetAsync("/guides")).Content.Headers.LastModified;

        using var request = new HttpRequestMessage(HttpMethod.Get, "/guides");
        request.Headers.IfModifiedSince = modified;

        Assert.Equal(HttpStatusCode.NotModified, (await http.SendAsync(request)).StatusCode);
    }

    [Fact]
    public async Task Without_a_build_of_the_user_interface_pages_are_simply_missing()
    {
        await using var application = new ApiFactory();

        Assert.Equal(HttpStatusCode.NotFound, (await application.CreateClient().GetAsync("/no-such-page")).StatusCode);
    }

    [Theory]
    [InlineData("/main-ODKQNTDI.js", true)]
    [InlineData("/chunk-lvEUoP-V.js", true)]
    [InlineData("/main.js", false)]
    [InlineData("/site-manifest.json", false)]
    public async Task Only_fingerprinted_files_are_cached_forever(string path, bool isImmutable)
    {
        var response = await factory.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(isImmutable, response.Headers.CacheControl!.ToString().Contains("immutable"));
    }

    [Fact]
    public async Task Unknown_api_paths_do_not_return_the_start_page()
    {
        var user = await factory.SignUpAsync();

        Assert.Equal(HttpStatusCode.NotFound, (await user.Http.GetAsync("/api/unknown")).StatusCode);
    }

    [Fact]
    public async Task Every_response_carries_security_headers()
    {
        var headers = (await factory.CreateClient().GetAsync("/health")).EnsureSuccessStatusCode().Headers;

        Assert.Equal("nosniff", headers.GetValues("X-Content-Type-Options").Single());
        Assert.Contains("frame-ancestors 'none'", headers.GetValues("Content-Security-Policy").Single());
        Assert.Contains("camera=(self)", headers.GetValues("Permissions-Policy").Single());
    }

    [Fact]
    public async Task Agents_can_be_browsed()
    {
        var http = (await factory.SignUpAsync()).Http;

        Assert.Equal(8, (await http.GetFromJsonAsync<AgentCard[]>("/api/agents"))!.Length);
        Assert.Equal(
            ["Technical Interviewer", "Code Reviewer"],
            (await http.GetFromJsonAsync<AgentCard[]>("/api/agents?skill=CODING"))!.Select(card => card.Name));
        Assert.Equal("Proctor", (await http.GetFromJsonAsync<AgentCard>("/api/agents/proctor"))!.Name);
        Assert.Equal(HttpStatusCode.NotFound, (await http.GetAsync("/api/agents/unknown")).StatusCode);
        Assert.StartsWith("flowchart", (await http.GetFromJsonAsync<WorkflowDiagramResponse>("/api/agents/workflow"))!.Mermaid);
    }

    [Fact]
    public async Task Unexpected_errors_stay_opaque()
    {
        var reports = new Mock<IReportRenderer>();
        reports.Setup(renderer => renderer.Render(It.IsAny<InterviewDetails>())).Throws(new InvalidOperationException("secret detail"));
        var user = await factory.SignUpAsync();
        var sessionId = await user.StartInterviewAsync();
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            (await context.Interviews.SingleAsync(session => session.Id == sessionId)).Terminate("Done", DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
        }

        using var broken = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton(reports.Object)));
        var http = broken.CreateClient();
        (await http.PostAsJsonAsync("/api/auth/login", new { user.Profile.Email, password = ApiFactory.Password })).EnsureSuccessStatusCode();
        var response = await http.GetAsync($"/api/interviews/{sessionId}/report");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.DoesNotContain("secret detail", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Development_offers_api_documentation()
    {
        using var development = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
        var http = development.CreateClient();

        Assert.Contains("/api/interviews", await http.GetStringAsync("/openapi/v1.json"));
        Assert.Equal(HttpStatusCode.OK, (await http.GetAsync("/swagger/index.html")).StatusCode);
    }

    [Fact]
    public async Task Production_requires_https()
    {
        using var production = factory.WithWebHostBuilder(builder => builder
            .UseEnvironment("Production")
            .UseSetting("AI:Mode", "Online")
            .UseSetting("AI:GeminiApiKey", "key")
            .UseSetting("PORT", "8080"));
        var http = production.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://interview.example.com") });

        var response = await http.PostAsJsonAsync(
            "/api/auth/register", new { email = $"{Guid.NewGuid():N}@example.com", password = ApiFactory.Password });

        response.EnsureSuccessStatusCode();
        Assert.Contains("secure", response.Headers.GetValues("Set-Cookie").Single());
        Assert.True(response.Headers.Contains("Strict-Transport-Security"));
    }

    [Fact]
    public void Production_refuses_the_offline_model()
    {
        using var production = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Production"));

        Assert.Throws<OptionsValidationException>(production.CreateClient);
    }

    public sealed class SiteFactory : ApiFactory
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            var root = Directory.CreateDirectory(Path.Combine(DataDirectory, "wwwroot")).FullName;
            foreach (var (page, content) in new[]
            {
                ("index.html", "home"), ("guides/index.html", "guides"), ("index.csr.html", "empty"), ("not-found/index.html", "missing")
            })
            {
                var file = Path.Combine(root, page);
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                File.WriteAllText(file, content);
            }
            foreach (var script in new[] { "main-ODKQNTDI.js", "chunk-lvEUoP-V.js", "main.js", "site-manifest.json" })
            {
                File.WriteAllText(Path.Combine(root, script), "//");
            }

            builder.UseWebRoot(root);
        }
    }
}
