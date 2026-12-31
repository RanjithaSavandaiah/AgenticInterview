using MysticMind.PostgresEmbed;

namespace AgenticInterview.Infrastructure.Tests;

/// <summary>A real PostgreSQL server, started once per test class. The first run downloads the binaries.</summary>
public sealed class PostgresServer : IAsyncLifetime
{
    private readonly PgServer _server = new("17");

    public async ValueTask InitializeAsync() => await _server.StartAsync();

    /// <summary>Points at a database that does not exist yet; the migrations create it.</summary>
    public string NewDatabase() => $"{_server.ConnectionString};Database=test_{Guid.NewGuid():N};Pooling=false";

    public async ValueTask DisposeAsync() => await _server.DisposeAsync();
}
