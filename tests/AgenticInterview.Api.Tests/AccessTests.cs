using System.Net;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;

namespace AgenticInterview.Api.Tests;

public sealed class AccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    public static TheoryData<string> SessionResources => ["", "/messages", "/report", "/debrief", "/events"];

    [Theory]
    [InlineData("/api/interviews/active")]
    [InlineData("/api/interviews/0195d3c0-0000-7000-8000-000000000000")]
    [InlineData("/api/agents")]
    [InlineData("/hubs/interview")]
    public async Task Visitors_are_turned_away(string path) =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync(path)).StatusCode);

    [Theory]
    [MemberData(nameof(SessionResources))]
    public async Task Interviews_of_others_do_not_exist(string resource)
    {
        var sessionId = await (await factory.SignUpAsync()).StartInterviewAsync();
        var stranger = await factory.SignUpAsync();

        Assert.Equal(HttpStatusCode.NotFound, (await stranger.Http.GetAsync($"/api/interviews/{sessionId}{resource}")).StatusCode);
    }

    [Fact]
    public async Task Recruiter_functions_are_closed_to_candidates()
    {
        var candidate = await factory.SignUpAsync();
        var sessionId = await candidate.StartInterviewAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await candidate.Http.GetAsync("/api/interviews/active")).StatusCode);
        Assert.Equal(
            HttpStatusCode.Forbidden,
            (await candidate.Http.PostAsJsonAsync($"/api/interviews/{sessionId}/terminate", new { reason = "I changed my mind" })).StatusCode);

        await using var connection = await candidate.ConnectAsync();
        await Assert.ThrowsAsync<HubException>(() => connection.InvokeAsync("Observe", sessionId));
    }

    [Fact]
    public async Task The_room_is_closed_to_strangers()
    {
        var sessionId = await (await factory.SignUpAsync()).StartInterviewAsync();
        await using var connection = await (await factory.SignUpAsync()).ConnectAsync();

        foreach (var (method, arguments) in new (string, object[])[]
        {
            ("Join", [sessionId]),
            ("Answer", [sessionId, new { id = Guid.NewGuid(), text = "Hello" }]),
            ("SubmitCode", [sessionId, Guid.NewGuid(), "code"]),
            ("AskForHelp", [sessionId, Guid.NewGuid(), "Hint"]),
            ("ReportViolation", [sessionId, "TabSwitch"]),
            ("Finish", [sessionId])
        })
        {
            await Assert.ThrowsAsync<HubException>(() => connection.InvokeCoreAsync(method, arguments));
        }
    }
}
