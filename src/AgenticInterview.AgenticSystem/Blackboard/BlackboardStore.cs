using System.Collections.Concurrent;
using AgenticInterview.Application.Abstractions;

namespace AgenticInterview.AgenticSystem.Blackboard;

/// <summary>
/// The interviews running on this instance. Lookups never create an entry, so requests with made-up
/// session ids cannot grow the store.
/// </summary>
public sealed class BlackboardStore : ILiveInterviews
{
    private readonly ConcurrentDictionary<Guid, InterviewBlackboard> _blackboards = new();

    public void Add(InterviewBlackboard blackboard) => _blackboards[blackboard.SessionId] = blackboard;

    public InterviewBlackboard? Find(Guid sessionId) => _blackboards.GetValueOrDefault(sessionId);

    LiveInterviewSnapshot? ILiveInterviews.Find(Guid sessionId) => Find(sessionId)?.Snapshot();

    public void Remove(Guid sessionId)
    {
        if (_blackboards.TryRemove(sessionId, out var blackboard))
        {
            blackboard.Close();
        }
    }
}
