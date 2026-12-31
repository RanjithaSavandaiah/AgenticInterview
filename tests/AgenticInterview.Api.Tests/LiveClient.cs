using System.Threading.Channels;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using Microsoft.AspNetCore.SignalR.Client;

namespace AgenticInterview.Api.Tests;

/// <summary>Collects what one hub connection receives and lets a test wait for it.</summary>
public sealed class LiveClient : IAsyncDisposable
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    private readonly Channel<TranscriptEntry> _messages = Channel.CreateUnbounded<TranscriptEntry>();
    private readonly Channel<(InterviewSessionStatus Status, string? Reason)> _statuses =
        Channel.CreateUnbounded<(InterviewSessionStatus, string?)>();

    private LiveClient(HubConnection connection)
    {
        Connection = connection;
        connection.On<TranscriptEntry>("MessagePosted", message => _messages.Writer.TryWrite(message));
        connection.On<InterviewSessionStatus, string?>("StatusChanged", (status, reason) => _statuses.Writer.TryWrite((status, reason)));
        connection.On<int, int>("StrikeRecorded", (count, _) => Strikes = count);
        connection.On<string>("CodeUpdated", code => Code = code);
        connection.On<string>("SummaryUpdated", summary => Summary = summary);
    }

    public HubConnection Connection { get; }

    public int Strikes { get; private set; }

    public string? Code { get; private set; }

    public string? Summary { get; private set; }

    public static async Task<LiveClient> ConnectAsync(TestUser user) => new(await user.ConnectAsync());

    public async Task<TranscriptEntry> NextMessageAsync(Func<TranscriptEntry, bool>? matches = null)
    {
        using var timeout = new CancellationTokenSource(Timeout);
        while (true)
        {
            var message = await _messages.Reader.ReadAsync(timeout.Token);
            if (matches?.Invoke(message) ?? true)
            {
                return message;
            }
        }
    }

    public Task<TranscriptEntry> NextFromAsync(string speaker) => NextMessageAsync(message => message.Speaker == speaker);

    public async Task<string?> WaitForStatusAsync(InterviewSessionStatus expected)
    {
        using var timeout = new CancellationTokenSource(Timeout);
        while (true)
        {
            var (status, reason) = await _statuses.Reader.ReadAsync(timeout.Token);
            if (status == expected)
            {
                return reason;
            }
        }
    }

    public ValueTask DisposeAsync() => Connection.DisposeAsync();
}
