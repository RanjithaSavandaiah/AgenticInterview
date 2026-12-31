using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace AgenticInterview.AgenticSystem.Telemetry;

/// <summary>
/// Business metrics. Agent, workflow and model telemetry (latency, tokens, tool calls) comes from the
/// frameworks and is published under the same source name.
/// </summary>
public static class InterviewTelemetry
{
    public const string SourceName = "AgenticInterview";
    public const string WorkflowSourceName = "Microsoft.Agents.AI.Workflows";

    private static readonly Meter Meter = new(SourceName);

    public static ActivitySource Activities { get; } = new(SourceName);

    public static Counter<long> InterviewsStarted { get; } =
        Meter.CreateCounter<long>("interviews.started", "{interview}", "Interviews the candidate has joined");

    public static Counter<long> InterviewsEnded { get; } =
        Meter.CreateCounter<long>("interviews.ended", "{interview}", "Interviews that ended, by status");

    public static Counter<long> ProctoringViolations { get; } =
        Meter.CreateCounter<long>("proctoring.violations", "{violation}", "Recorded strikes, by type");
}
