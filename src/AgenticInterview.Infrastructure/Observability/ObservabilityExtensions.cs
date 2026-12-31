using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace AgenticInterview.Infrastructure.Observability;

internal static class ObservabilityExtensions
{
    // Agent Framework, workflows and AI clients are configured to report under the application's own name.
    private static readonly string[] Sources = ["AgenticInterview", "Microsoft.Agents.AI.Workflows", "Npgsql"];
    private const string CacheMeter = "Microsoft.Extensions.Caching.Memory.MemoryCache";

    /// <summary>Exports to the standard OTEL_EXPORTER_OTLP_ENDPOINT; without it, nothing leaves the process.</summary>
    public static IServiceCollection AddObservability(this IServiceCollection services, IConfiguration configuration)
    {
        // Publishes hits, misses and evictions of the first cache level.
        services.Configure<MemoryCacheOptions>(options => options.TrackStatistics = true);

        var telemetry = services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService("AgenticInterview"))
            .WithTracing(tracing => tracing
                .AddSource(Sources)
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation())
            .WithMetrics(metrics => metrics
                .AddMeter([.. Sources, CacheMeter])
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation());

        if (!string.IsNullOrWhiteSpace(configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
        {
            telemetry.UseOtlpExporter();
        }

        return services;
    }
}
