using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Interfaces;

namespace AgenticInterview.Domain.Events;

public sealed record InterviewCreatedEvent(Guid SessionId) : IDomainEvent;

public sealed record InterviewStartedEvent(Guid SessionId) : IDomainEvent;

public sealed record InterviewCompletedEvent(Guid SessionId) : IDomainEvent;

public sealed record InterviewTerminatedEvent(Guid SessionId, string Reason) : IDomainEvent;

public sealed record ProctoringIncidentRecordedEvent(
    Guid SessionId,
    Guid IncidentId,
    ProctoringViolationType Type,
    int StrikeCount,
    int StrikeLimit) : IDomainEvent;
