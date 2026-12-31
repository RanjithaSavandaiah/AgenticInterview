using System.Net;
using System.Net.ServerSentEvents;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AgenticInterview.Api.Tests;

public sealed class DemoTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Visitors_can_watch_a_complete_interview_from_the_inside()
    {
        using var demo = Configure("Demo:ThinkingTime", "00:00:00");
        await using var stream = await demo.CreateClient().GetStreamAsync("/api/demo/interview");
        var events = (await SseParser.Create(stream).EnumerateAsync().ToListAsync())
            .ToLookup(item => item.EventType, item => JsonElement.Parse(item.Data));

        var messages = events["messagePosted"].ToLookup(message => message.GetProperty("isInternal").GetBoolean(), message => Text(message, "speaker"));
        Assert.Equal(
            [
                "Moderator", "Candidate", "Technical Interviewer", "Candidate", "Technical Interviewer", "Candidate",
                "Behavioral Interviewer", "Candidate", "Moderator"
            ],
            messages[false]);
        Assert.Equal(["Code Reviewer", "Fact Checker", "Proctor"], messages[true].Order());
        Assert.Contains("BookAsync", Text(events["codeSubmitted"].Single(), "code"));
        Assert.Equal(4, events["summaryUpdated"].Count());
        Assert.Contains("outbox table", events["passagesFound"].Single().GetProperty("passages")[0].GetString());
        Assert.Equal(82, events["interviewEvaluated"].Single().GetProperty("technicalScore").GetInt32());

        var steps = events["stepChanged"].ToLookup(step => step.GetProperty("isRunning").GetBoolean(), step => Text(step, "step"));
        Assert.Equal(steps[true].Order(), steps[false].Order());
        Assert.Superset(new HashSet<string?>(["welcome", "candidate", "proctor", "evaluation"]), steps[true].ToHashSet());

        // One trace, in which every span but the first has a parent.
        var spans = events["spanEnded"].ToList();
        var ids = spans.Select(span => Text(span, "id")).ToHashSet();
        Assert.Equal("demo interview", Text(Assert.Single(spans, span => !ids.Contains(Text(span, "parentId"))), "name"));
        Assert.Contains(spans, span => Text(span, "name") == "execute_tool search_candidate_resume");
    }

    [Fact]
    public async Task Each_address_gets_a_limited_number_of_demos()
    {
        using var demo = Configure("RateLimiting:DemosPerMinute", "1");
        var http = demo.CreateClient();

        using var first = await http.GetAsync("/api/demo/interview", HttpCompletionOption.ResponseHeadersRead);
        using var second = await http.GetAsync("/api/demo/interview", HttpCompletionOption.ResponseHeadersRead);

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.TooManyRequests), (first.StatusCode, second.StatusCode));
    }

    private WebApplicationFactory<Program> Configure(string setting, string value) =>
        factory.WithWebHostBuilder(builder => builder.UseSetting(setting, value));

    private static string? Text(JsonElement element, string property) => element.GetProperty(property).GetString();
}
