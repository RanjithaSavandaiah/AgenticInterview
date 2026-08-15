using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace AgenticInterview.Infrastructure.Observability;

/// <summary>
/// Centralized OpenTelemetry-compatible metrics for the interview system.
/// Uses .NET's built-in <see cref="System.Diagnostics.Metrics.Meter"/> API
/// so metrics can be exported to Prometheus, Grafana, Azure Monitor, etc.
/// </summary>
public class InterviewMetrics : IDisposable
{
    private readonly Meter _meter;

    // --- Counters ---
    public Counter<long> InterviewsStarted { get; }
    public Counter<long> InterviewsCompleted { get; }
    public Counter<long> ProctoringViolations { get; }
    public Counter<long> AgentInvocations { get; }
    public Counter<long> AiFallbacks { get; }

    // --- Histograms ---
    public Histogram<double> AgentExecutionDuration { get; }
    public Histogram<double> ApiRequestDuration { get; }

    // --- Activity Sources for Distributed Tracing ---
    public static readonly ActivitySource ActivitySource = new("AgenticInterview");

    public InterviewMetrics(IMeterFactory meterFactory)
    {
        _meter = meterFactory.Create(new MeterOptions("AgenticInterview") { Version = "1.0.0" });

        InterviewsStarted = _meter.CreateCounter<long>("interviews.started", "sessions", "Total interviews started");
        InterviewsCompleted = _meter.CreateCounter<long>("interviews.completed", "sessions", "Total interviews completed");
        ProctoringViolations = _meter.CreateCounter<long>("proctoring.violations", "events", "Total proctoring violations detected");
        AgentInvocations = _meter.CreateCounter<long>("agent.invocations", "calls", "Total AI agent invocations");
        AiFallbacks = _meter.CreateCounter<long>("ai.fallbacks", "events", "Total AI fallback activations");

        AgentExecutionDuration = _meter.CreateHistogram<double>("agent.execution.duration", "ms", "Agent execution duration in milliseconds");
        ApiRequestDuration = _meter.CreateHistogram<double>("api.request.duration", "ms", "API request processing duration in milliseconds");
    }

    public void Dispose()
    {
        _meter.Dispose();
    }
}
