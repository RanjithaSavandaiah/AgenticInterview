using Npgsql;

namespace AgenticInterview.Infrastructure.Persistence;

/// <summary>Accepts both the .NET form of a connection string and the <c>postgresql://</c> address that most providers show.</summary>
internal static class PostgresConnectionString
{
    /// <summary>Returns the form that Npgsql understands, or <c>null</c> when the value does not describe a PostgreSQL server.</summary>
    public static string? Normalize(string value)
    {
        try
        {
            var connection = Uri.TryCreate(value.Trim(), UriKind.Absolute, out var address) && address.Scheme is "postgres" or "postgresql"
                ? FromAddress(address)
                : new NpgsqlConnectionStringBuilder(value);
            return string.IsNullOrWhiteSpace(connection.Host) ? null : connection.ConnectionString;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static NpgsqlConnectionStringBuilder FromAddress(Uri address)
    {
        // Only the first colon separates: a password may contain more of them.
        var credentials = address.UserInfo.Split(':', 2).Select(Uri.UnescapeDataString).ToArray();
        var connection = new NpgsqlConnectionStringBuilder
        {
            Host = address.Host,
            Port = address.IsDefaultPort ? NpgsqlConnection.DefaultPort : address.Port,
            Database = Uri.UnescapeDataString(address.AbsolutePath.TrimStart('/')),
            Username = credentials[0],
            Password = credentials.ElementAtOrDefault(1)
        };

        foreach (var parameter in address.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            // "sslmode=verify-full" and "channel_binding=require" are called "SslMode=VerifyFull" and "ChannelBinding=Require" here.
            var (name, setting) = parameter.Split('=', 2) is [var key, var text] ? (key, Uri.UnescapeDataString(text)) : (parameter, "");
            name = name.Replace("_", "", StringComparison.Ordinal);
            connection[name] = name.Equals("sslmode", StringComparison.OrdinalIgnoreCase)
                ? setting.Replace("-", "", StringComparison.Ordinal)
                : setting;
        }

        return connection;
    }
}
