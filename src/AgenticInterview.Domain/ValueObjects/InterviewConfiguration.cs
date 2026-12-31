using AgenticInterview.Domain.Enums;

namespace AgenticInterview.Domain.ValueObjects;

public sealed record InterviewConfiguration(
    int DurationMinutes,
    int StrikeLimit,
    InterviewFocus Focus = InterviewFocus.Mixed,
    ExperienceLevel Level = ExperienceLevel.Mid,
    InterviewerStyle Style = InterviewerStyle.Friendly,
    InterviewLength Length = InterviewLength.Full,
    InterviewMode Mode = InterviewMode.Exam)
{
    public TimeSpan Duration => TimeSpan.FromMinutes(DurationMinutes);

    public bool HasTechnicalPart => Focus is not (InterviewFocus.Behavioral or InterviewFocus.RecruiterScreen);

    public bool HasBehavioralPart => Focus is InterviewFocus.Mixed or InterviewFocus.Behavioral or InterviewFocus.RecruiterScreen;
}
