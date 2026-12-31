namespace AgenticInterview.Domain.Enums;

public enum InterviewFocus
{
    /// <summary>Technical questions followed by behavioral ones.</summary>
    Mixed,
    Technical,
    Coding,
    SystemDesign,
    Behavioral,
    RecruiterScreen
}

public enum ExperienceLevel
{
    Junior,
    Mid,
    Senior,
    Lead
}

public enum InterviewerStyle
{
    Friendly,
    Neutral,
    Challenging
}

public enum InterviewLength
{
    Quick,
    Full
}

public enum InterviewMode
{
    /// <summary>For learning: no proctoring, and the notes of all agents are shown afterwards.</summary>
    Practice,

    /// <summary>Realistic conditions: proctored, and internal notes stay with the recruiter.</summary>
    Exam
}
