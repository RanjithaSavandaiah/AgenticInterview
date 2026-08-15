using System.Collections.Generic;
using System.Diagnostics;
using AgenticInterview.Infrastructure.Observability;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AgenticInterview.Infrastructure.Tests.Observability;

public class ObservabilityTests
{
    [Fact]
    public void ActivitySources_ContainsDefaultAndAgenticSources()
    {
        Assert.Contains("AgenticInterview", ObservabilityConfiguration.ActivitySources);
        Assert.Contains("AgenticInterview.Agents", ObservabilityConfiguration.ActivitySources);
        Assert.Contains("AgenticInterview.AI", ObservabilityConfiguration.ActivitySources);
        Assert.Contains("Experimental.Microsoft.Agents.AI", ObservabilityConfiguration.ActivitySources);
    }

    [Fact]
    public void MeterNames_ContainsExpectedGenAiMeters()
    {
        Assert.Contains("AgenticInterview", ObservabilityConfiguration.MeterNames);
        Assert.Contains("AgenticInterview.Agents", ObservabilityConfiguration.MeterNames);
        Assert.Contains("Experimental.Microsoft.Agents.AI", ObservabilityConfiguration.MeterNames);
        Assert.Contains("Microsoft.Extensions.AI", ObservabilityConfiguration.MeterNames);
    }

    [Fact]
    public void InterviewMetrics_CanIncrementCountersWithoutError()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMetrics();
        services.AddSingleton<InterviewMetrics>();
        var provider = services.BuildServiceProvider();
        var metrics = provider.GetRequiredService<InterviewMetrics>();

        metrics.InterviewsStarted.Add(1, new KeyValuePair<string, object?>("session.id", "test-session-123"));
        metrics.AgentInvocations.Add(1, new KeyValuePair<string, object?>("agent.name", "Technical Interviewer"));
        metrics.ProctoringViolations.Add(1, new KeyValuePair<string, object?>("violation.type", "TabSwitch"));

        // If no exception thrown, counters execute cleanly
        Assert.True(true);
    }

    [Fact]
    public void InterviewMetrics_CanRecordExecutionDurations()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMetrics();
        services.AddSingleton<InterviewMetrics>();
        var provider = services.BuildServiceProvider();
        var metrics = provider.GetRequiredService<InterviewMetrics>();

        metrics.AgentExecutionDuration.Record(125.5, new KeyValuePair<string, object?>("agent.name", "Moderator"));
        metrics.ApiRequestDuration.Record(45.2, new KeyValuePair<string, object?>("endpoint", "/api/interview/start"));

        Assert.True(true);
    }

    [Fact]
    public void DistributedTracing_ActivitySource_CreatesActivityWhenListened()
    {
        using var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == "AgenticInterview",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData
        };
        ActivitySource.AddActivityListener(listener);

        using var activity = InterviewMetrics.ActivitySource.StartActivity("TestInterviewCycle");

        Assert.NotNull(activity);
        Assert.Equal("TestInterviewCycle", activity.OperationName);
    }

    [Fact]
    public void AddInterviewObservability_RegistersServicesInDI()
    {
        var services = new ServiceCollection();
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "Observability:EnableConsoleExporter", "false" }
        };
        IConfiguration config = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        services.AddInterviewObservability(config);
        var provider = services.BuildServiceProvider();

        Assert.NotNull(provider);
    }
}
