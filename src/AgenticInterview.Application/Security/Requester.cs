using AgenticInterview.Domain.Enums;

namespace AgenticInterview.Application.Security;

/// <summary>The authenticated user on whose behalf a request runs.</summary>
public readonly record struct Requester(Guid UserId, UserRole Role)
{
    public bool IsRecruiter => Role == UserRole.Recruiter;
}
