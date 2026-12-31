using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.AgenticSystem.Blackboard;

public sealed record PendingIncident(Guid Id, ProctoringViolationType Type);

public enum Reception
{
    Accepted,

    /// <summary>The same reply was sent before, for example because the connection broke before the confirmation.</summary>
    Duplicate,

    /// <summary>The candidate has sent more than the interviewer can take in.</summary>
    Full
}

/// <summary>
/// Shared, thread-safe state of one running interview. Agents never call each other: they read from and
/// write to the blackboard, while the hub feeds candidate input into it.
/// </summary>
[SuppressMessage("Design", "CA1001", Justification = "The token source uses no timer or wait handle, so it holds nothing to release.")]
public sealed class InterviewBlackboard(InterviewBrief brief, TimeProvider clock)
{
    private const int MaxQueuedReplies = 8;

    private readonly Lock _gate = new();
    private readonly List<TranscriptEntry> _transcript = [];
    private readonly List<PendingIncident> _incidents = [];
    private readonly HashSet<Guid> _receivedReplies = [];
    private readonly CancellationTokenSource _stopping = new();
    private readonly TaskCompletionSource _joined = NewSignal();
    private readonly Channel<CandidateReply> _replies =
        Channel.CreateBounded<CandidateReply>(new BoundedChannelOptions(MaxQueuedReplies) { SingleReader = true });

    private TaskCompletionSource _changed = NewSignal();
    private string? _candidateCode;
    private string? _recruiterSummary;
    private bool _closed;

    public InterviewBrief Brief { get; } = brief;

    public Guid SessionId => Brief.SessionId;

    /// <summary>Cancelled as soon as the interview is terminated.</summary>
    public CancellationToken Stopping => _stopping.Token;

    public LiveInterviewSnapshot Snapshot()
    {
        lock (_gate)
        {
            return new LiveInterviewSnapshot([.. _transcript], _candidateCode, _recruiterSummary);
        }
    }

    public TranscriptEntry Post(string speaker, string content, TranscriptAudience audience, int? spokenSeconds = null)
    {
        var entry = new TranscriptEntry(speaker, content, clock.GetUtcNow(), audience, spokenSeconds);
        lock (_gate)
        {
            _transcript.Add(entry);
            SignalChange();
        }

        return entry;
    }

    public void SetCandidateCode(string code)
    {
        lock (_gate)
        {
            _candidateCode = code;
        }
    }

    public void SetRecruiterSummary(string summary)
    {
        lock (_gate)
        {
            _recruiterSummary = summary;
        }
    }

    public void AddIncident(PendingIncident incident)
    {
        lock (_gate)
        {
            _incidents.Add(incident);
        }
    }

    /// <summary>Hands over the incidents nobody has analyzed yet.</summary>
    public IReadOnlyList<PendingIncident> TakeIncidents()
    {
        lock (_gate)
        {
            PendingIncident[] pending = [.. _incidents];
            _incidents.Clear();
            return pending;
        }
    }

    public void MarkCandidateJoined() => _joined.TrySetResult();

    public async Task<bool> WaitForCandidateAsync(TimeSpan timeout, CancellationToken cancellationToken)
    {
        try
        {
            await _joined.Task.WaitAsync(timeout, clock, cancellationToken);
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }

    /// <summary>Questions the interviewer must not ask again in this turn.</summary>
    public IReadOnlyList<string> QuestionsToAvoid { get; set; } = [];

    /// <summary>
    /// Decides about a reply before anything is published, so that neither a refused nor a repeated one ends up in
    /// the transcript.
    /// </summary>
    public Reception Receive(Guid replyId)
    {
        lock (_gate)
        {
            if (_receivedReplies.Contains(replyId))
            {
                return Reception.Duplicate;
            }

            if (_replies.Reader.Count >= MaxQueuedReplies)
            {
                return Reception.Full;
            }

            _receivedReplies.Add(replyId);
            return Reception.Accepted;
        }
    }

    /// <summary>Queues a reply for the interviewer; returns <c>false</c> when the queue is full.</summary>
    public bool TryReply(CandidateReply reply) => _replies.Writer.TryWrite(reply);

    /// <summary>Waits for the candidate; running out of time counts as finishing the interview.</summary>
    public async Task<CandidateReply> ReadReplyAsync(TimeSpan timeLeft, CancellationToken cancellationToken)
    {
        if (timeLeft <= TimeSpan.Zero)
        {
            return CandidateReply.EndInterview;
        }

        CandidateReply reply;
        try
        {
            reply = await _replies.Reader.ReadAsync(cancellationToken).AsTask().WaitAsync(timeLeft, clock, cancellationToken);
        }
        catch (TimeoutException)
        {
            return CandidateReply.EndInterview;
        }

        while (_replies.Reader.TryRead(out var next))
        {
            reply = reply.Merge(next);
        }

        return reply;
    }

    /// <summary>Streams the transcript from the beginning until the interview closes.</summary>
    public async IAsyncEnumerable<TranscriptEntry> WatchAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var position = 0;
        while (true)
        {
            TranscriptEntry[] batch;
            Task changed;
            bool closed;
            lock (_gate)
            {
                batch = [.. _transcript[position..]];
                changed = _changed.Task;
                closed = _closed;
            }

            foreach (var entry in batch)
            {
                yield return entry;
            }

            position += batch.Length;
            if (closed)
            {
                yield break;
            }

            await changed.WaitAsync(cancellationToken);
        }
    }

    /// <summary>Aborts the running workflow.</summary>
    public void Stop() => _stopping.Cancel();

    /// <summary>Ends all transcript streams.</summary>
    public void Close()
    {
        lock (_gate)
        {
            _closed = true;
            SignalChange();
        }
    }

    private void SignalChange()
    {
        _changed.TrySetResult();
        _changed = NewSignal();
    }

    private static TaskCompletionSource NewSignal() => new(TaskCreationOptions.RunContinuationsAsynchronously);
}
