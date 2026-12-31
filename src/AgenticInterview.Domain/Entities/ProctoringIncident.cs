using AgenticInterview.Domain.Common;
using AgenticInterview.Domain.Enums;

namespace AgenticInterview.Domain.Entities;

public sealed class ProctoringIncident : BaseEntity
{
    internal ProctoringIncident(ProctoringViolationType type, DateTimeOffset occurredAtUtc)
    {
        Type = type;
        OccurredAtUtc = occurredAtUtc;
    }

    public ProctoringViolationType Type { get; private set; }

    public DateTimeOffset OccurredAtUtc { get; private set; }

    /// <summary>The proctoring agent's explanation, added after the strike has been recorded.</summary>
    public string? Analysis { get; private set; }

    internal void Explain(string analysis) => Analysis = analysis;
}
