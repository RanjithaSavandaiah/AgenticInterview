using AgenticInterview.Application.Abstractions;
using AgenticInterview.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace AgenticInterview.Infrastructure.Tests;

public sealed class ServiceTests
{
    [Fact]
    public void Passwords_are_hashed_with_a_salt_and_verified()
    {
        var hasher = new BCryptPasswordHasher();
        var hash = hasher.Hash("password1");

        Assert.NotEqual(hash, hasher.Hash("password1"));
        Assert.True(hasher.Verify("password1", hash));
        Assert.False(hasher.Verify("password2", hash));
        Assert.False(hasher.Verify("password1", null));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("http://localhost:4317")]
    public async Task Telemetry_works_with_and_without_a_collector(string? endpoint)
    {
        await using var host = await TestHost.StartAsync(new() { ["OTEL_EXPORTER_OTLP_ENDPOINT"] = endpoint });

        Assert.NotNull(host.Services.GetRequiredService<TracerProvider>());
        Assert.NotNull(host.Services.GetRequiredService<MeterProvider>());
        Assert.IsType<BCryptPasswordHasher>(host.Services.GetRequiredService<IPasswordHasher>());
    }
}
