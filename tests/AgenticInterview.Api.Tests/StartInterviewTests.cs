using System.Net;
using AgenticInterview.Api.Controllers;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.Api.Tests;

public sealed class StartInterviewTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Repeating_a_request_returns_the_same_interview()
    {
        var user = await factory.SignUpAsync();
        var key = Guid.NewGuid().ToString();

        var ids = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => StartAsync(user, key)));

        Assert.Single(ids.Distinct());
        Assert.Equal(2, (await user.Http.GetFromJsonAsync<UserDto>("/api/auth/me", ApiFactory.Json))!.RemainingInterviewsToday);
    }

    [Fact]
    public async Task The_daily_limit_applies()
    {
        var user = await factory.SignUpAsync();
        for (var i = 0; i < 3; i++)
        {
            await user.StartInterviewAsync();
        }

        Assert.Equal(HttpStatusCode.PaymentRequired, (await user.Http.PostAsync("/api/interviews", TestUser.InterviewForm())).StatusCode);
    }

    [Theory]
    [InlineData("resume.exe", "text", HttpStatusCode.BadRequest)]
    [InlineData("resume.pdf", "not a pdf", HttpStatusCode.BadRequest)]
    [InlineData("resume.pdf", "%PDF-1.7 broken", HttpStatusCode.UnprocessableEntity)]
    [InlineData("resume.txt", "   ", HttpStatusCode.UnprocessableEntity)]
    public async Task Unusable_uploads_are_rejected_without_using_the_allowance(string name, string content, HttpStatusCode expected)
    {
        var user = await factory.SignUpAsync();

        var response = await user.Http.PostAsync("/api/interviews", TestUser.InterviewForm(name, content));

        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal(3, (await user.Http.GetFromJsonAsync<UserDto>("/api/auth/me", ApiFactory.Json))!.RemainingInterviewsToday);
    }

    [Fact]
    public async Task Both_files_are_required()
    {
        var user = await factory.SignUpAsync();

        var response = await user.Http.PostAsync("/api/interviews", new MultipartFormDataContent { { new StringContent("x"), "other" } });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task The_candidate_decides_what_to_practice()
    {
        var user = await factory.SignUpAsync();
        var form = TestUser.InterviewForm();
        form.Add(new StringContent("SystemDesign"), "focus");
        form.Add(new StringContent("Lead"), "level");
        form.Add(new StringContent("Practice"), "mode");

        var response = await user.Http.PostAsync("/api/interviews", form);
        var sessionId = (await response.Content.ReadFromJsonAsync<StartInterviewResponse>())!.SessionId;

        Assert.Equal(
            new InterviewConfiguration(30, 3, InterviewFocus.SystemDesign, ExperienceLevel.Lead, Mode: InterviewMode.Practice),
            (await user.GetStatusAsync(sessionId)).Configuration);
    }

    private static async Task<Guid> StartAsync(TestUser user, string key)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/interviews") { Content = TestUser.InterviewForm() };
        request.Headers.Add("X-Idempotency-Key", key);
        var response = await user.Http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<StartInterviewResponse>())!.SessionId;
    }
}
