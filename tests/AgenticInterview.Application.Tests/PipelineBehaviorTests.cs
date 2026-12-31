using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.PipelineBehaviors;
using AgenticInterview.Application.Security;
using AgenticInterview.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;

namespace AgenticInterview.Application.Tests;

public sealed class PipelineBehaviorTests
{
    private static readonly Requester Owner = new(Guid.NewGuid(), UserRole.Candidate);
    private static readonly Requester Stranger = new(Guid.NewGuid(), UserRole.Candidate);
    private static readonly Guid SessionId = Guid.NewGuid();

    [Fact]
    public async Task Invalid_requests_never_reach_the_handler()
    {
        var validator = new InlineValidator<PlainRequest>();
        validator.RuleFor(request => request.Name).NotEmpty();
        var behavior = new ValidationBehavior<PlainRequest, string>([validator]);

        await Assert.ThrowsAsync<ValidationException>(() => behavior.Handle(new PlainRequest(""), Fail, default));
        Assert.Equal("done", await behavior.Handle(new PlainRequest("name"), Succeed, default));
    }

    [Theory]
    [InlineData(100, LogLevel.Debug)]
    [InlineData(900, LogLevel.Warning)]
    public async Task Slow_requests_are_logged_as_warnings_and_without_their_content(int milliseconds, LogLevel expected)
    {
        var clock = new FakeTimeProvider();
        var logger = new FakeLogger<LoggingBehavior<PlainRequest, string>>();

        await new LoggingBehavior<PlainRequest, string>(clock, logger).Handle(
            new PlainRequest("secret"),
            _ =>
            {
                clock.Advance(TimeSpan.FromMilliseconds(milliseconds));
                return Task.FromResult("done");
            },
            default);

        Assert.Equal(expected, logger.LatestRecord.Level);
        Assert.Equal($"Handled PlainRequest in {milliseconds} ms", logger.LatestRecord.Message);
    }

    [Fact]
    public async Task Owners_and_recruiters_have_access()
    {
        Assert.Equal("done", await AccessAsync(new SessionRequest(SessionId, Owner)));
        Assert.Equal("done", await AccessAsync(new SessionRequest(SessionId, TestData.Recruiter)));
    }

    [Fact]
    public async Task Other_peoples_interviews_look_like_missing_ones()
    {
        var foreign = await Assert.ThrowsAsync<NotFoundException>(() => AccessAsync(new SessionRequest(SessionId, Stranger)));
        var missing = await Assert.ThrowsAsync<NotFoundException>(() => AccessAsync(new SessionRequest(Guid.NewGuid(), Stranger)));

        Assert.Equal(missing.Message, foreign.Message);
    }

    [Fact]
    public async Task Recruiter_requests_are_closed_to_candidates()
    {
        await Assert.ThrowsAsync<ForbiddenException>(() => AccessAsync(new RecruiterRequest(Owner)));
        Assert.Equal("done", await AccessAsync(new RecruiterRequest(TestData.Recruiter)));
    }

    [Fact]
    public async Task Requests_without_a_session_pass() => Assert.Equal("done", await AccessAsync(new PlainRequest("name")));

    private static Task<string> AccessAsync<TRequest>(TRequest request) where TRequest : notnull
    {
        var interviews = new Mock<IInterviewRepository>();
        interviews.Setup(repository => repository.FindOwnerAsync(SessionId, It.IsAny<CancellationToken>())).ReturnsAsync(Owner.UserId);
        return new SessionAccessBehavior<TRequest, string>(interviews.Object).Handle(request, Succeed, default);
    }

    private static Task<string> Succeed(CancellationToken cancellationToken) => Task.FromResult("done");

    private static Task<string> Fail(CancellationToken cancellationToken) => throw new InvalidOperationException("The handler was called.");

    public sealed record PlainRequest(string Name) : IRequest<string>;

    private sealed record SessionRequest(Guid SessionId, Requester Requester) : ISessionRequest;

    private sealed record RecruiterRequest(Requester Requester) : IRecruiterRequest;
}
