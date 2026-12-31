using MediatR;
using Microsoft.Extensions.Logging;

namespace AgenticInterview.Application.PipelineBehaviors;

public sealed partial class LoggingBehavior<TRequest, TResponse>(
    TimeProvider clock,
    ILogger<LoggingBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private static readonly TimeSpan SlowRequestThreshold = TimeSpan.FromMilliseconds(500);

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Only the request name is logged: payloads contain resumes, answers and passwords.
        var name = typeof(TRequest).Name;
        var startedAt = clock.GetTimestamp();

        var response = await next(cancellationToken);

        var elapsed = clock.GetElapsedTime(startedAt);
        LogHandled(elapsed > SlowRequestThreshold ? LogLevel.Warning : LogLevel.Debug, name, elapsed.TotalMilliseconds);
        return response;
    }

    [LoggerMessage(Message = "Handled {RequestName} in {ElapsedMs:F0} ms")]
    private partial void LogHandled(LogLevel level, string requestName, double elapsedMs);
}
