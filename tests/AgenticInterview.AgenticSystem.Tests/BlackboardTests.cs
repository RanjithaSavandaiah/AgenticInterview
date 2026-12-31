using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using Microsoft.Extensions.Time.Testing;

namespace AgenticInterview.AgenticSystem.Tests;

public sealed class BlackboardTests
{
    private readonly FakeTimeProvider _clock = new();
    private readonly InterviewBlackboard _blackboard;

    public BlackboardTests() => _blackboard = new InterviewBlackboard(InterviewWorld.Brief, _clock);

    [Fact]
    public void Snapshots_contain_the_current_state()
    {
        _blackboard.Post("Candidate", "Hello", TranscriptAudience.Everyone);
        _blackboard.SetCandidateCode("code");
        _blackboard.SetRecruiterSummary("summary");

        var snapshot = _blackboard.Snapshot();

        Assert.Equal(new TranscriptEntry("Candidate", "Hello", _clock.GetUtcNow()), Assert.Single(snapshot.Transcript));
        Assert.Equal(("code", "summary"), (snapshot.CandidateCode, snapshot.RecruiterSummary));
    }

    [Fact]
    public void Incidents_are_handed_over_once()
    {
        var incident = new PendingIncident(Guid.NewGuid(), ProctoringViolationType.Copy);
        _blackboard.AddIncident(incident);

        Assert.Equal([incident], _blackboard.TakeIncidents());
        Assert.Empty(_blackboard.TakeIncidents());
    }

    [Fact]
    public async Task Waiting_for_the_candidate_ends_with_the_join_or_the_timeout()
    {
        var late = _blackboard.WaitForCandidateAsync(TimeSpan.FromMinutes(1), default);
        _clock.Advance(TimeSpan.FromMinutes(1));
        Assert.False(await late);

        _blackboard.MarkCandidateJoined();
        Assert.True(await _blackboard.WaitForCandidateAsync(TimeSpan.FromMinutes(1), default));
    }

    [Fact]
    public async Task Queued_replies_become_one_turn()
    {
        _blackboard.TryReply(new CandidateReply(Answer: "First."));
        _blackboard.TryReply(new CandidateReply(Code: "v1"));
        _blackboard.TryReply(new CandidateReply(Answer: "Second."));
        _blackboard.TryReply(new CandidateReply(Code: "v2"));

        var reply = await _blackboard.ReadReplyAsync(TimeSpan.FromMinutes(1), default);

        Assert.Equal(new CandidateReply("First. Second.", "v2"), reply);
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(false, false, false)]
    public void A_merged_turn_ends_the_interview_if_any_part_does(bool first, bool second, bool expected) =>
        Assert.Equal(expected, new CandidateReply(EndsInterview: first).Merge(new CandidateReply(EndsInterview: second)).EndsInterview);

    [Fact]
    public async Task Running_out_of_time_ends_the_interview()
    {
        Assert.Equal(CandidateReply.EndInterview, await _blackboard.ReadReplyAsync(TimeSpan.Zero, default));

        var pending = _blackboard.ReadReplyAsync(TimeSpan.FromMinutes(5), default);
        _clock.Advance(TimeSpan.FromMinutes(5));
        Assert.Equal(CandidateReply.EndInterview, await pending);
    }

    [Fact]
    public void Flooding_is_rejected()
    {
        var accepted = Enumerable.Range(0, 100).Count(_ => _blackboard.TryReply(new CandidateReply("spam")));

        Assert.Equal(8, accepted);
        Assert.Equal(Reception.Full, _blackboard.Receive(Guid.NewGuid()));
    }

    [Fact]
    public async Task Watching_replays_the_past_and_follows_until_the_end()
    {
        _blackboard.Post("Moderator", "Welcome", TranscriptAudience.Everyone);
        var seen = new List<string>();
        var watching = Task.Run(async () =>
        {
            await foreach (var entry in _blackboard.WatchAsync())
            {
                lock (seen)
                {
                    seen.Add(entry.Content);
                }
            }
        });

        await InterviewWorld.UntilAsync(() => Count() == 1);
        _blackboard.Post("Candidate", "Hello", TranscriptAudience.Everyone);
        await InterviewWorld.UntilAsync(() => Count() == 2);
        _blackboard.Close();
        await watching;

        Assert.Equal(["Welcome", "Hello"], seen);

        int Count()
        {
            lock (seen)
            {
                return seen.Count;
            }
        }
    }

    [Fact]
    public void Stopping_cancels_the_interview()
    {
        _blackboard.Stop();

        Assert.True(_blackboard.Stopping.IsCancellationRequested);
    }

    [Fact]
    public void The_store_never_creates_entries_on_lookup()
    {
        var store = new BlackboardStore();
        ILiveInterviews live = store;
        Assert.Null(store.Find(_blackboard.SessionId));
        Assert.Null(live.Find(_blackboard.SessionId));

        store.Add(_blackboard);
        Assert.Same(_blackboard, store.Find(_blackboard.SessionId));
        Assert.NotNull(live.Find(_blackboard.SessionId));

        store.Remove(_blackboard.SessionId);
        store.Remove(_blackboard.SessionId);
        Assert.Null(store.Find(_blackboard.SessionId));
    }
}
