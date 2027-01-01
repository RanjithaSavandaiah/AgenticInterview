using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Hosting;
using AgenticInterview.Application.Features.Interviews;
using AgenticInterview.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

namespace AgenticInterview.AgenticSystem.Tests;

public sealed class InterviewHostTests : IAsyncLifetime
{
    private readonly InterviewWorld _world = new();
    private readonly InterviewBlackboard _blackboard;

    public InterviewHostTests() => _blackboard = _world.NewBlackboard();

    public async ValueTask InitializeAsync() => await _world.Host.StartAsync(TestContext.Current.CancellationToken);

    [Fact]
    public async Task A_finished_interview_is_stored_and_cleaned_up()
    {
        _world.Host.Enqueue(_blackboard);
        _blackboard.MarkCandidateJoined();
        _blackboard.TryReply(CandidateReply.EndInterview);

        await FinishedAsync();

        Assert.Equal(_blackboard.SessionId, Sent<BeginInterviewCommand>().SessionId);
        var completed = Sent<CompleteInterviewCommand>();
        Assert.Equal(new InterviewEvaluation(90, 70, "Hire."), completed.Debrief!.Evaluation);
        Assert.NotEmpty(completed.Transcript);
        _world.Resumes.Verify(resumes => resumes.IndexAsync(InterviewWorld.Brief.CandidateId, "Ten years of C#.", It.IsAny<CancellationToken>()));
        _world.Resumes.Verify(resumes => resumes.RemoveAsync(InterviewWorld.Brief.CandidateId, It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task Interviews_nobody_joins_are_closed()
    {
        _world.Host.Enqueue(_blackboard);
        await WaitingAsync();

        _world.Clock.Advance(_world.Options.JoinTimeout);
        await FinishedAsync();

        Assert.Equal("The candidate did not join in time.", Sent<AbortInterviewCommand>().Reason);
    }

    [Fact]
    public async Task A_terminated_interview_keeps_its_transcript()
    {
        _world.Host.Enqueue(_blackboard);
        _blackboard.MarkCandidateJoined();
        await InterviewWorld.UntilAsync(() => _blackboard.Snapshot().Transcript.Count > 0);

        _blackboard.Stop();
        await FinishedAsync();

        Assert.Equal(AgentCatalog.Moderator.Name, Assert.Single(Sent<AbortInterviewCommand>().Transcript).Speaker);
    }

    [Fact]
    public async Task An_interview_that_ends_early_stops_indexing_the_resume()
    {
        _world.Resumes
            .Setup(resumes => resumes.IndexAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns((Guid _, string _, CancellationToken cancellationToken) => Task.Delay(Timeout.Infinite, cancellationToken));
        _world.Host.Enqueue(_blackboard);
        await WaitingAsync();

        _blackboard.Stop();
        await FinishedAsync();

        Assert.DoesNotContain(_world.Logs.GetSnapshot(), record => record.Message.Contains("could not be indexed"));
    }

    [Fact]
    public async Task Shutting_down_waits_until_running_interviews_are_stored()
    {
        _world.Host.Enqueue(_blackboard);
        await WaitingAsync();

        await _world.Host.StopAsync(TestContext.Current.CancellationToken);

        Assert.Contains("service restart", Sent<AbortInterviewCommand>().Reason);
        Assert.Null(_world.Blackboards.Find(_blackboard.SessionId));
    }

    [Fact]
    public async Task Shutting_down_also_closes_interviews_that_never_got_a_slot()
    {
        using var world = new InterviewWorld(new InterviewOptions { MaxConcurrentInterviews = 1 });
        var queued = new InterviewBlackboard(InterviewWorld.Brief with { SessionId = Guid.NewGuid() }, world.Clock);
        await world.Host.StartAsync(TestContext.Current.CancellationToken);
        world.Host.Enqueue(world.NewBlackboard());
        world.Host.Enqueue(queued);
        await InterviewWorld.UntilAsync(() => world.Logs.GetSnapshot().Any(record => record.Message.Contains("waiting for its candidate")));

        await world.Host.StopAsync(TestContext.Current.CancellationToken);

        Assert.Equal(
            [InterviewWorld.Brief.SessionId, queued.SessionId],
            world.Sender.Invocations.Select(invocation => invocation.Arguments[0]).OfType<AbortInterviewCommand>().Select(command => command.SessionId));
    }

    [Fact]
    public async Task Failures_are_contained()
    {
        _world.Resumes
            .Setup(resumes => resumes.IndexAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new IOException("disk"));
        _world.Resumes
            .Setup(resumes => resumes.RemoveAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new IOException("disk"));
        _world.Sender
            .Setup(sender => sender.Send(It.IsAny<IRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("database"));

        _world.Host.Enqueue(_blackboard);
        _blackboard.MarkCandidateJoined();
        await FinishedAsync();

        Assert.Contains("technical problem", Sent<AbortInterviewCommand>().Reason);
        await LoggedAsync("could not be indexed");
        await LoggedAsync("failed");
        await LoggedAsync("could not be closed");
        await LoggedAsync("could not be removed");
        Assert.False(_world.Host.ExecuteTask!.IsCompleted);
    }

    [Fact]
    public async Task Interviews_end_before_the_web_server_stops()
    {
        await _world.Host.StartingAsync(CancellationToken.None);
        await _world.Host.StartedAsync(CancellationToken.None);
        _world.Host.Enqueue(_blackboard);
        await WaitingAsync();
        var stream = Task.Run(async () =>
        {
            await foreach (var _ in _blackboard.WatchAsync())
            {
            }
        });

        await _world.Host.StoppingAsync(TestContext.Current.CancellationToken);

        await stream.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        Assert.NotNull(Sent<AbortInterviewCommand>());

        var late = new InterviewBlackboard(InterviewWorld.Brief with { SessionId = Guid.NewGuid() }, _world.Clock);
        _world.Host.Enqueue(late);
        Assert.Null(_world.Blackboards.Find(late.SessionId));
        await _world.Host.StoppedAsync(CancellationToken.None);
    }

    [Fact]
    public async Task Abandoned_interviews_are_closed_regularly_even_after_an_error()
    {
        var logger = new FakeLogger<StaleInterviewSweeper>();
        _world.Sender
            .SetupSequence(sender => sender.Send(It.IsAny<IRequest<int>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("database"))
            .ReturnsAsync(1)
            .ReturnsAsync(2);
        using var sweeper = new StaleInterviewSweeper(_world.ScopedSender, _world.Clock, logger);

        await sweeper.StartAsync(TestContext.Current.CancellationToken);
        await InterviewWorld.UntilAsync(() => logger.Collector.Count == 1);
        await InterviewWorld.UntilAsync(() =>
        {
            _world.Clock.Advance(TimeSpan.FromMinutes(10));
            return logger.Collector.Count >= 2;
        });
        await sweeper.StopAsync(TestContext.Current.CancellationToken);

        Assert.Equal([LogLevel.Error, LogLevel.Debug], logger.Collector.GetSnapshot().Take(2).Select(record => record.Level));
        _world.Sender.Verify(sender => sender.Send(new CloseStaleInterviewsCommand(TimeSpan.FromHours(2)), It.IsAny<CancellationToken>()));
        _world.Sender.Verify(sender => sender.Send(new DeleteExpiredInterviewsCommand(), It.IsAny<CancellationToken>()));
    }

    public async ValueTask DisposeAsync()
    {
        await _world.Host.StopAsync(CancellationToken.None);
        _world.Dispose();
    }

    private Task FinishedAsync() => InterviewWorld.UntilAsync(() => _world.Blackboards.Find(_blackboard.SessionId) is null);

    private Task WaitingAsync() => LoggedAsync("waiting for its candidate");

    private Task LoggedAsync(string text) =>
        InterviewWorld.UntilAsync(() => _world.Logs.GetSnapshot().Any(record => record.Message.Contains(text)));

    private TCommand Sent<TCommand>() =>
        _world.Sender.Invocations.Select(invocation => invocation.Arguments[0]).OfType<TCommand>().Single();
}
