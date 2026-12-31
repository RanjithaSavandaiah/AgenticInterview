using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.Security;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using MediatR;

namespace AgenticInterview.Application.Features.Interviews;

public sealed record GetInterviewStatusQuery(Guid SessionId, Requester Requester) : IRequest<InterviewStatusDto>, ISessionRequest;

public sealed record GetInterviewMessagesQuery(Guid SessionId, Requester Requester)
    : IRequest<IReadOnlyList<TranscriptEntry>>, ISessionRequest;

public sealed record GetInterviewReportQuery(Guid SessionId, Requester Requester) : IRequest<byte[]>, ISessionRequest;

/// <summary>Detailed feedback; available once the interview has ended.</summary>
public sealed record GetInterviewDebriefQuery(Guid SessionId, Requester Requester) : IRequest<InterviewDebriefDto>, ISessionRequest;

public sealed record GetMyInterviewsQuery(Guid UserId) : IRequest<IReadOnlyList<InterviewSummaryDto>>;

public sealed record GetActiveInterviewsQuery(Requester Requester) : IRequest<IReadOnlyList<ActiveInterviewDto>>, IRecruiterRequest;

public sealed class InterviewQueryHandler(IInterviewRepository interviews, ILiveInterviews live, IReportRenderer reports) :
    IRequestHandler<GetInterviewStatusQuery, InterviewStatusDto>,
    IRequestHandler<GetInterviewMessagesQuery, IReadOnlyList<TranscriptEntry>>,
    IRequestHandler<GetInterviewReportQuery, byte[]>,
    IRequestHandler<GetInterviewDebriefQuery, InterviewDebriefDto>,
    IRequestHandler<GetMyInterviewsQuery, IReadOnlyList<InterviewSummaryDto>>,
    IRequestHandler<GetActiveInterviewsQuery, IReadOnlyList<ActiveInterviewDto>>
{
    private const int HistoryLength = 50;

    public async Task<InterviewStatusDto> Handle(GetInterviewStatusQuery request, CancellationToken cancellationToken) =>
        ToStatus(await GetDetailsAsync(request.SessionId, cancellationToken), request.Requester);
    public async Task<IReadOnlyList<TranscriptEntry>> Handle(GetInterviewMessagesQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<TranscriptEntry> transcript = live.Find(request.SessionId)?.Transcript
            ?? (await GetDetailsAsync(request.SessionId, cancellationToken)).Session.Transcript;

        return [.. transcript.Where(entry => request.Requester.IsRecruiter || entry.Audience == TranscriptAudience.Everyone)];
    }

    public async Task<byte[]> Handle(GetInterviewReportQuery request, CancellationToken cancellationToken)
    {
        var details = await GetDetailsAsync(request.SessionId, cancellationToken);
        return details.Session.HasEnded
            ? reports.Render(details)
            : throw new ConflictException("The report is available once the interview has ended.");
    }

    public async Task<InterviewDebriefDto> Handle(GetInterviewDebriefQuery request, CancellationToken cancellationToken)
    {
        var details = await GetDetailsAsync(request.SessionId, cancellationToken);
        var session = details.Session;
        if (!session.HasEnded)
        {
            throw new ConflictException("Feedback is available once the interview has ended.");
        }

        var showsNotes = request.Requester.IsRecruiter || session.Configuration.Mode == InterviewMode.Practice;
        return new InterviewDebriefDto(
            ToStatus(details, request.Requester),
            [.. session.AnswerReviews.OrderBy(review => review.Number)],
            [.. session.LearningPoints],
            DeliveryStatistics.From(session.Transcript),
            [.. session.Transcript.Where(entry => showsNotes && entry.Audience == TranscriptAudience.Recruiters)],
            session.DeletedAfterUtc);
    }

    public Task<IReadOnlyList<InterviewSummaryDto>> Handle(GetMyInterviewsQuery request, CancellationToken cancellationToken) =>
        interviews.ListRecentAsync(request.UserId, HistoryLength, cancellationToken);

    public Task<IReadOnlyList<ActiveInterviewDto>> Handle(GetActiveInterviewsQuery request, CancellationToken cancellationToken) =>
        interviews.ListActiveAsync(cancellationToken);

    private InterviewStatusDto ToStatus(InterviewDetails details, Requester requester)
    {
        var (session, candidate, job) = details;
        var snapshot = live.Find(session.Id);

        return new InterviewStatusDto(
            session.Id,
            candidate.Name,
            job.Title,
            session.Status,
            session.Incidents.Count,
            session.Configuration,
            session.StartedAtUtc,
            session.EndedAtUtc,
            session.TerminationReason,
            session.Evaluation,
            requester.IsRecruiter ? new RecruiterView(snapshot?.CandidateCode, snapshot?.RecruiterSummary) : null);
    }

    private async Task<InterviewDetails> GetDetailsAsync(Guid sessionId, CancellationToken cancellationToken) =>
        await interviews.FindDetailsAsync(sessionId, cancellationToken) ?? throw new NotFoundException("Interview not found.");
}
