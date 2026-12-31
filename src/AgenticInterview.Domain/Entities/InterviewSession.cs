using AgenticInterview.Domain.Common;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Events;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.Domain.Entities;

public sealed class InterviewSession : AggregateRoot
{
    /// <summary>Interviews are deleted after this time. The user interface and the privacy policy promise the same.</summary>
    public const int RetentionDays = 30;

    private readonly List<ProctoringIncident> _incidents = [];
    private readonly List<TranscriptEntry> _transcript = [];
    private readonly List<AnswerReview> _answerReviews = [];
    private readonly List<LearningPoint> _learningPoints = [];

    public InterviewSession(
        Guid userId,
        Guid candidateProfileId,
        Guid jobDescriptionId,
        InterviewConfiguration configuration,
        DateTimeOffset createdAtUtc,
        Guid? requestId = null)
        : this(userId, candidateProfileId, jobDescriptionId)
    {
        RequestId = requestId;
        Configuration = configuration;
        CreatedAtUtc = createdAtUtc;
        Raise(new InterviewCreatedEvent(Id));
    }

    // EF Core cannot bind owned types through a constructor.
    private InterviewSession(Guid userId, Guid candidateProfileId, Guid jobDescriptionId)
    {
        UserId = userId;
        CandidateProfileId = candidateProfileId;
        JobDescriptionId = jobDescriptionId;
    }

    public Guid UserId { get; private set; }

    public Guid CandidateProfileId { get; private set; }

    public Guid JobDescriptionId { get; private set; }

    /// <summary>Chosen by the client. Repeating a request finds this interview instead of starting another one.</summary>
    public Guid? RequestId { get; private set; }

    public InterviewConfiguration Configuration { get; private set; } = null!;

    public InterviewSessionStatus Status { get; private set; }

    public DateTimeOffset? StartedAtUtc { get; private set; }

    public DateTimeOffset? EndedAtUtc { get; private set; }

    public string? TerminationReason { get; private set; }

    /// <summary>Null while running, and when the evaluator could not produce a trustworthy result.</summary>
    public InterviewEvaluation? Evaluation { get; private set; }

    /// <summary>Optimistic concurrency token.</summary>
    public int Version { get; private set; }

    public IReadOnlyCollection<ProctoringIncident> Incidents => _incidents;

    public IReadOnlyCollection<TranscriptEntry> Transcript => _transcript;

    public IReadOnlyCollection<AnswerReview> AnswerReviews => _answerReviews;

    public IReadOnlyCollection<LearningPoint> LearningPoints => _learningPoints;

    public DateTimeOffset DeletedAfterUtc => CreatedAtUtc.AddDays(RetentionDays);

    public bool HasEnded => Status is InterviewSessionStatus.Completed or InterviewSessionStatus.Terminated;

    public void Start(DateTimeOffset now)
    {
        if (Status != InterviewSessionStatus.NotStarted)
        {
            throw new InvalidOperationException($"An interview cannot be started from the {Status} state.");
        }

        Status = InterviewSessionStatus.InProgress;
        StartedAtUtc = now;
        Version++;
        Raise(new InterviewStartedEvent(Id));
    }

    /// <summary>Records a strike and terminates the interview once the limit is reached. Practice is not proctored.</summary>
    public void RecordIncident(ProctoringViolationType type, DateTimeOffset now)
    {
        if (Status != InterviewSessionStatus.InProgress || Configuration.Mode == InterviewMode.Practice)
        {
            return;
        }

        var incident = new ProctoringIncident(type, now);
        _incidents.Add(incident);
        Version++;
        Raise(new ProctoringIncidentRecordedEvent(Id, incident.Id, type, _incidents.Count, Configuration.StrikeLimit));

        if (_incidents.Count >= Configuration.StrikeLimit)
        {
            Terminate("Maximum proctoring strikes exceeded.", now);
        }
    }

    public void ExplainIncidents(IReadOnlyCollection<Guid> incidentIds, string analysis)
    {
        foreach (var incident in _incidents.Where(incident => incidentIds.Contains(incident.Id)))
        {
            incident.Explain(analysis);
        }

        Version++;
    }

    public void ArchiveTranscript(IEnumerable<TranscriptEntry> entries)
    {
        _transcript.Clear();
        _transcript.AddRange(entries);
        Version++;
    }

    public void Complete(InterviewDebrief? debrief, DateTimeOffset now)
    {
        if (Status != InterviewSessionStatus.InProgress)
        {
            throw new InvalidOperationException($"An interview cannot be completed from the {Status} state.");
        }

        Status = InterviewSessionStatus.Completed;
        Evaluation = debrief?.Evaluation;
        _answerReviews.AddRange(debrief?.Answers ?? []);
        _learningPoints.AddRange(debrief?.LearningPoints ?? []);
        EndedAtUtc = now;
        Version++;
        Raise(new InterviewCompletedEvent(Id));
    }

    /// <summary>Ends the interview early. Ending an interview that is already over has no effect.</summary>
    public void Terminate(string reason, DateTimeOffset now)
    {
        if (HasEnded)
        {
            return;
        }

        Status = InterviewSessionStatus.Terminated;
        TerminationReason = reason;
        EndedAtUtc = now;
        Version++;
        Raise(new InterviewTerminatedEvent(Id, reason));
    }
}
