using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using Microsoft.AspNetCore.SignalR;

namespace AgenticInterview.Api.Realtime;

internal static class InterviewGroups
{
    public static string Candidate(Guid sessionId) => $"candidate:{sessionId}";

    public static string Recruiters(Guid sessionId) => $"recruiters:{sessionId}";
}

/// <summary>Decides who hears what: internal notes, code and summaries only go to recruiters.</summary>
public sealed class SignalRInterviewNotifier(IHubContext<InterviewHub, IInterviewClient> hub) : IInterviewNotifier
{
    public Task MessagePostedAsync(Guid sessionId, TranscriptEntry entry, CancellationToken cancellationToken = default) =>
        (entry.Audience == TranscriptAudience.Everyone ? Everyone(sessionId) : Recruiters(sessionId)).MessagePosted(entry);

    public Task StatusChangedAsync(Guid sessionId, InterviewSessionStatus status, string? reason, CancellationToken cancellationToken = default) =>
        Everyone(sessionId).StatusChanged(status, reason);

    public Task StrikeRecordedAsync(Guid sessionId, int strikeCount, int strikeLimit, CancellationToken cancellationToken = default) =>
        Everyone(sessionId).StrikeRecorded(strikeCount, strikeLimit);

    public Task CodeUpdatedAsync(Guid sessionId, string code, CancellationToken cancellationToken = default) =>
        Recruiters(sessionId).CodeUpdated(code);

    public Task SummaryUpdatedAsync(Guid sessionId, string summary, CancellationToken cancellationToken = default) =>
        Recruiters(sessionId).SummaryUpdated(summary);

    private IInterviewClient Everyone(Guid sessionId) =>
        hub.Clients.Groups(InterviewGroups.Candidate(sessionId), InterviewGroups.Recruiters(sessionId));

    private IInterviewClient Recruiters(Guid sessionId) => hub.Clients.Group(InterviewGroups.Recruiters(sessionId));
}
