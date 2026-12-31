using System.Diagnostics;
using AgenticInterview.AgenticSystem.Telemetry;

namespace AgenticInterview.AgenticSystem.Demo;

/// <summary>Reports the spans of a single trace while they end, next to whatever OpenTelemetry exports.</summary>
internal sealed class SpanRecorder : IDisposable
{
    private const int MaxTagLength = 80;

    private readonly ActivityListener _listener;

    public SpanRecorder(ActivityTraceId trace, DateTime startedAt, Action<SpanEnded> report)
    {
        _listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name is InterviewTelemetry.SourceName or InterviewTelemetry.WorkflowSourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> options) =>
                options.TraceId == trace ? ActivitySamplingResult.AllDataAndRecorded : ActivitySamplingResult.None,
            ActivityStopped = activity =>
            {
                if (activity.TraceId == trace)
                {
                    report(ToSpan(activity, startedAt));
                }
            }
        };
        ActivitySource.AddActivityListener(_listener);
    }

    public void Dispose() => _listener.Dispose();

    private static SpanEnded ToSpan(Activity activity, DateTime startedAt) => new(
        activity.SpanId.ToString(),
        activity.ParentSpanId == default ? null : activity.ParentSpanId.ToString(),
        activity.DisplayName,
        Math.Round((activity.StartTimeUtc - startedAt).TotalMilliseconds, 1),
        Math.Round(activity.Duration.TotalMilliseconds, 1),
        activity.TagObjects
            .Select(tag => (tag.Key, Value: tag.Value?.ToString() ?? string.Empty))
            .Where(tag => tag.Value.Length is > 0 and <= MaxTagLength)
            .ToDictionary(tag => tag.Key, tag => tag.Value));
}
