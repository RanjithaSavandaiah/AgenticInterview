using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace AgenticInterview.Infrastructure.Observability;

/// <summary>
/// Configures OpenTelemetry observability for the Agentic System, LLM Chat Clients, and API endpoints,
/// strictly following Microsoft Agent Framework (MAF) and OpenTelemetry GenAI Semantic Conventions.
/// </summary>
public static class ObservabilityConfiguration
{
    public const string ServiceName = "AgenticInterview";
    public const string ServiceVersion = "1.0.0";

    /// <summary>
    /// Telemetry sources emitted across the Agentic System and MAF infrastructure.
    /// </summary>
    public static readonly string[] ActivitySources = [
        "AgenticInterview",
        "AgenticInterview.Agents",
        "AgenticInterview.AI",
        "Experimental.Microsoft.Agents.AI" // Default MAF source name
    ];

    /// <summary>
    /// Telemetry meters emitted across the Agentic System and MAF infrastructure.
    /// </summary>
    public static readonly string[] MeterNames = [
        "AgenticInterview",
        "AgenticInterview.Agents",
        "Experimental.Microsoft.Agents.AI",
        "Microsoft.Extensions.AI"
    ];

    /// <summary>
    /// Adds OpenTelemetry tracing, metrics, and logging exporters to the service collection.
    /// Configures Aspire / OTLP endpoints if specified or falls back to Console logging in development.
    /// </summary>
    public static IServiceCollection AddInterviewObservability(this IServiceCollection services, IConfiguration configuration)
    {
        var resourceBuilder = ResourceBuilder.CreateDefault()
            .AddService(serviceName: ServiceName, serviceVersion: ServiceVersion);

        var otlpEndpoint = configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] 
            ?? configuration["Observability:OtlpEndpoint"];

        var enableConsoleExporter = configuration.GetValue<bool>("Observability:EnableConsoleExporter", true);

        // --- Tracing ---
        services.AddOpenTelemetry()
            .WithTracing(tracing =>
            {
                tracing.SetResourceBuilder(resourceBuilder);

                foreach (var source in ActivitySources)
                {
                    tracing.AddSource(source);
                }

                tracing.AddAspNetCoreInstrumentation();
                tracing.AddHttpClientInstrumentation();

                if (!string.IsNullOrWhiteSpace(otlpEndpoint))
                {
                    tracing.AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(otlpEndpoint);
                    });
                }

                if (enableConsoleExporter)
                {
                    tracing.AddConsoleExporter();
                }
            })
            // --- Metrics ---
            .WithMetrics(metrics =>
            {
                metrics.SetResourceBuilder(resourceBuilder);

                foreach (var meter in MeterNames)
                {
                    metrics.AddMeter(meter);
                }

                if (!string.IsNullOrWhiteSpace(otlpEndpoint))
                {
                    metrics.AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(otlpEndpoint);
                    });
                }

                if (enableConsoleExporter)
                {
                    metrics.AddConsoleExporter();
                }
            });

        services.AddSingleton<InterviewMetrics>();

        return services;
    }
}
