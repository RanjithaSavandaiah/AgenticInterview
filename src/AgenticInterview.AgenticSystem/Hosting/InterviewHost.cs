using System.Collections.Concurrent;
using System.Threading.Channels;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Workflows;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.Features.Interviews;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AgenticInterview.AgenticSystem.Hosting;

/// <summary>Runs interviews in the background, each from the candidate joining to the stored result.</summary>
public sealed partial class InterviewHost(
    BlackboardStore blackboards,
    InterviewRunner runner,
    ScopedSender sender,
    IResumeSearch resumes,
    IOptions<InterviewOptions> options,
    ILogger<InterviewHost> logger) : BackgroundService, IHostedLifecycleService
{
    private readonly Channel<InterviewBlackboard> _queue = Channel.CreateUnbounded<InterviewBlackboard>();
    private readonly ConcurrentDictionary<Guid, Task> _running = new();
    private readonly SemaphoreSlim _slots = new(options.Value.MaxConcurrentInterviews);

    public void Enqueue(InterviewBlackboard blackboard)
    {
        blackboards.Add(blackboard);
        if (!_queue.Writer.TryWrite(blackboard))
        {
            // Shutting down. The interview stays unstarted in the database until StaleInterviewSweeper closes it.
            blackboards.Remove(blackboard.SessionId);
        }
    }

    public Task StartingAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StartedAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>
    /// Ends the interviews before the web server stops. The other way round, open event streams would use up the
    /// shutdown timeout, because they only end together with their interview.
    /// </summary>
    public Task StoppingAsync(CancellationToken cancellationToken) => StopAsync(cancellationToken);

    public Task StoppedAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _queue.Writer.TryComplete();
        return base.StopAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Deliberately not cancelled by the stopping token: interviews that are still queued during a shutdown
        // pass through RunAsync as well, which closes them properly instead of leaving them open forever.
        await foreach (var blackboard in _queue.Reader.ReadAllAsync(CancellationToken.None))
        {
            await _slots.WaitAsync(CancellationToken.None);
            _running[blackboard.SessionId] = RunAsync(blackboard, stoppingToken);
        }

        await Task.WhenAll(_running.Values);
    }

    private async Task RunAsync(InterviewBlackboard blackboard, CancellationToken stoppingToken)
    {
        // Yield first so that the entry in _running exists before this method can remove it.
        await Task.Yield();
        LogRunning(blackboard.SessionId);

        using (var cancellation = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken, blackboard.Stopping))
        {
            var indexing = IndexResumeAsync(blackboard, cancellation.Token);
            if (await ConductAsync(blackboard, cancellation.Token) is { } abortReason)
            {
                await AbortAsync(blackboard, abortReason);
            }

            await indexing;
        }

        await CleanUpAsync(blackboard);
    }

    /// <summary>Returns why the interview could not be completed, or <c>null</c> when it was.</summary>
    private async Task<string?> ConductAsync(InterviewBlackboard blackboard, CancellationToken cancellationToken)
    {
        try
        {
            if (!await blackboard.WaitForCandidateAsync(options.Value.JoinTimeout, cancellationToken))
            {
                return "The candidate did not join in time.";
            }

            await sender.SendAsync(new BeginInterviewCommand(blackboard.SessionId), cancellationToken);
            var debrief = await runner.RunAsync(blackboard, cancellationToken);
            await sender.SendAsync(
                new CompleteInterviewCommand(blackboard.SessionId, debrief, blackboard.Snapshot().Transcript), cancellationToken);
            return null;
        }
        catch (Exception) when (cancellationToken.IsCancellationRequested)
        {
            // If a strike or a recruiter ended the interview, its original reason is already stored and wins.
            return "The interview was interrupted by a service restart.";
        }
        catch (Exception exception)
        {
            LogFailed(exception, blackboard.SessionId);
            return "The interview ended because of a technical problem.";
        }
    }

    private async Task AbortAsync(InterviewBlackboard blackboard, string reason)
    {
        try
        {
            await sender.SendAsync(
                new AbortInterviewCommand(blackboard.SessionId, reason, blackboard.Snapshot().Transcript), CancellationToken.None);
        }
        catch (Exception exception)
        {
            LogAbortFailed(exception, blackboard.SessionId);
        }
    }

    private async Task IndexResumeAsync(InterviewBlackboard blackboard, CancellationToken cancellationToken)
    {
        try
        {
            await resumes.IndexAsync(blackboard.Brief.CandidateId, blackboard.Brief.ResumeText, cancellationToken);
        }
        catch (Exception) when (cancellationToken.IsCancellationRequested)
        {
            // The interview ended first, so nobody will search this resume.
        }
        catch (Exception exception)
        {
            // Interviewers still see the start of the resume in their instructions.
            LogIndexingFailed(exception, blackboard.SessionId);
        }
    }

    private async Task CleanUpAsync(InterviewBlackboard blackboard)
    {
        blackboards.Remove(blackboard.SessionId);
        _running.TryRemove(blackboard.SessionId, out _);
        _slots.Release();

        try
        {
            await resumes.RemoveAsync(blackboard.Brief.CandidateId, CancellationToken.None);
        }
        catch (Exception exception)
        {
            LogRemovalFailed(exception, blackboard.SessionId);
        }
    }

    [LoggerMessage(LogLevel.Information, "Interview {SessionId} is waiting for its candidate")]
    private partial void LogRunning(Guid sessionId);

    [LoggerMessage(LogLevel.Error, "Interview {SessionId} failed")]
    private partial void LogFailed(Exception exception, Guid sessionId);

    [LoggerMessage(LogLevel.Error, "Interview {SessionId} could not be closed")]
    private partial void LogAbortFailed(Exception exception, Guid sessionId);

    [LoggerMessage(LogLevel.Warning, "The resume for interview {SessionId} could not be indexed")]
    private partial void LogIndexingFailed(Exception exception, Guid sessionId);

    [LoggerMessage(LogLevel.Warning, "The resume index for interview {SessionId} could not be removed")]
    private partial void LogRemovalFailed(Exception exception, Guid sessionId);
}
