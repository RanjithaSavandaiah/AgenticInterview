using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.Application.Abstractions;

/// <summary>Reports what the participants of an interview say, submit and note down.</summary>
public interface IConversationNotifier
{
    Task MessagePostedAsync(Guid sessionId, TranscriptEntry entry, CancellationToken cancellationToken = default);

    Task CodeUpdatedAsync(Guid sessionId, string code, CancellationToken cancellationToken = default);

    Task SummaryUpdatedAsync(Guid sessionId, string summary, CancellationToken cancellationToken = default);
}

/// <summary>Pushes live interview changes to connected clients.</summary>
public interface IInterviewNotifier : IConversationNotifier
{
    Task StatusChangedAsync(Guid sessionId, InterviewSessionStatus status, string? reason, CancellationToken cancellationToken = default);

    Task StrikeRecordedAsync(Guid sessionId, int strikeCount, int strikeLimit, CancellationToken cancellationToken = default);
}
