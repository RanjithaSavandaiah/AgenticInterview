using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.AgenticSystem.Demo;

public sealed record StepChanged(string Step, bool IsRunning);

public sealed record MessagePosted(string Speaker, string Content, bool IsInternal);

public sealed record CodeSubmitted(string Code);

public sealed record SummaryUpdated(string Summary);

/// <summary>What the vector search returned for an agent's question about the resume.</summary>
public sealed record PassagesFound(string Query, IReadOnlyList<string> Passages);

/// <summary>A finished OpenTelemetry span. Times are milliseconds since the start of the demo.</summary>
public sealed record SpanEnded(
    string Id, string? ParentId, string Name, double Start, double Duration, IReadOnlyDictionary<string, string> Tags);

public sealed record InterviewEvaluated(
    int? TechnicalScore,
    int? BehavioralScore,
    string Recommendation,
    IReadOnlyList<AnswerReview> Answers,
    IReadOnlyList<string> PracticeTopics);

/// <summary>Everything a demo can report. The union makes the list complete and checked by the compiler.</summary>
public union DemoEvent(StepChanged, MessagePosted, CodeSubmitted, SummaryUpdated, PassagesFound, SpanEnded, InterviewEvaluated);
