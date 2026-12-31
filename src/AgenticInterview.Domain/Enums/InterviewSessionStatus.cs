namespace AgenticInterview.Domain.Enums;

public enum InterviewSessionStatus
{
    /// <summary>Created, waiting for the candidate to enter the room.</summary>
    NotStarted,
    InProgress,
    Completed,
    Terminated
}
