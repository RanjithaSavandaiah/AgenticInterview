using AgenticInterview.Application.Features.Interviews;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AgenticInterview.AgenticSystem.Hosting;

/// <summary>Closes interviews that were left open because their process crashed, and deletes those that are too old.</summary>
public sealed partial class StaleInterviewSweeper(ScopedSender sender, TimeProvider clock, ILogger<StaleInterviewSweeper> logger)
    : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);

    // Longer than any interview including the time to join, so running interviews are left alone.
    private static readonly TimeSpan StaleAfter = TimeSpan.FromHours(2);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval, clock);
        while (true)
        {
            await SweepAsync(stoppingToken);
            await timer.WaitForNextTickAsync(stoppingToken);
        }
    }

    private async Task SweepAsync(CancellationToken cancellationToken)
    {
        try
        {
            LogSwept(
                await sender.SendAsync(new CloseStaleInterviewsCommand(StaleAfter), cancellationToken),
                await sender.SendAsync(new DeleteExpiredInterviewsCommand(), cancellationToken));
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            LogFailed(exception);
        }
    }

    [LoggerMessage(LogLevel.Debug, "Closed {Closed} abandoned interviews and deleted {Deleted} expired ones")]
    private partial void LogSwept(int closed, int deleted);

    [LoggerMessage(LogLevel.Error, "Old interviews could not be cleaned up")]
    private partial void LogFailed(Exception exception);
}
