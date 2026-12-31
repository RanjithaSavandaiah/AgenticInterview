namespace AgenticInterview.Application.Security;

/// <summary>
/// A user-initiated request against one interview. The pipeline rejects it unless the requester
/// owns the interview or is a recruiter.
/// </summary>
public interface ISessionRequest
{
    Guid SessionId { get; }

    Requester Requester { get; }
}

/// <summary>A user-initiated request that only recruiters may make.</summary>
public interface IRecruiterRequest
{
    Requester Requester { get; }
}
