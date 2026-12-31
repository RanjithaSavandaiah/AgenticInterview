using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Interfaces;
using AgenticInterview.Domain.ValueObjects;
using MediatR;

namespace AgenticInterview.Application.Features.Interviews;

// Commands issued by the interview engine itself. They carry no requester and must never be bound to an API endpoint.

public sealed record BeginInterviewCommand(Guid SessionId) : IRequest;

public sealed record ExplainIncidentsCommand(Guid SessionId, IReadOnlyCollection<Guid> IncidentIds, string Analysis) : IRequest;

public sealed record CompleteInterviewCommand(
    Guid SessionId,
    InterviewDebrief? Debrief,
    IReadOnlyList<TranscriptEntry> Transcript) : IRequest;

/// <summary>Terminates the interview if it is still open and stores what was said.</summary>
public sealed record AbortInterviewCommand(Guid SessionId, string Reason, IReadOnlyList<TranscriptEntry> Transcript) : IRequest;

/// <summary>Closes interviews whose process died before it could end them.</summary>
public sealed record CloseStaleInterviewsCommand(TimeSpan OlderThan) : IRequest<int>;

/// <summary>Deletes interviews, including resumes and transcripts, whose retention period is over.</summary>
public sealed record DeleteExpiredInterviewsCommand : IRequest<int>;

public sealed class InterviewLifecycleHandler(IInterviewRepository interviews, IUnitOfWork unitOfWork, TimeProvider clock) :
    IRequestHandler<BeginInterviewCommand>,
    IRequestHandler<ExplainIncidentsCommand>,
    IRequestHandler<CompleteInterviewCommand>,
    IRequestHandler<AbortInterviewCommand>,
    IRequestHandler<CloseStaleInterviewsCommand, int>,
    IRequestHandler<DeleteExpiredInterviewsCommand, int>
{
    private const int DeletionBatchSize = 100;

    public async Task Handle(BeginInterviewCommand request, CancellationToken cancellationToken)
    {
        var session = await interviews.GetRequiredAsync(request.SessionId, cancellationToken);
        session.Start(clock.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task Handle(ExplainIncidentsCommand request, CancellationToken cancellationToken)
    {
        var session = await interviews.GetRequiredAsync(request.SessionId, cancellationToken);
        session.ExplainIncidents(request.IncidentIds, request.Analysis);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task Handle(CompleteInterviewCommand request, CancellationToken cancellationToken)
    {
        var session = await interviews.GetRequiredAsync(request.SessionId, cancellationToken);
        session.ArchiveTranscript(request.Transcript);
        session.Complete(request.Debrief, clock.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task Handle(AbortInterviewCommand request, CancellationToken cancellationToken)
    {
        var session = await interviews.GetRequiredAsync(request.SessionId, cancellationToken);
        session.ArchiveTranscript(request.Transcript);
        session.Terminate(request.Reason, clock.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> Handle(CloseStaleInterviewsCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var stale = await interviews.ListStaleAsync(now - request.OlderThan, cancellationToken);
        foreach (var session in stale)
        {
            session.Terminate("The interview was interrupted by a service restart.", now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return stale.Count;
    }

    public async Task<int> Handle(DeleteExpiredInterviewsCommand request, CancellationToken cancellationToken)
    {
        // In batches, so that neither memory nor a transaction grows with the size of the backlog.
        var createdBefore = clock.GetUtcNow().AddDays(-InterviewSession.RetentionDays);
        var deleted = 0;
        while (await interviews.ListCreatedBeforeAsync(createdBefore, DeletionBatchSize, cancellationToken) is { Count: > 0 } expired)
        {
            await interviews.RemoveAsync(expired, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            deleted += expired.Count;
        }

        return deleted;
    }
}
