using AgenticInterview.Domain.Common;

namespace AgenticInterview.Domain.Entities;

public sealed class CandidateProfile : AggregateRoot
{
    public CandidateProfile(string name, string email, string resumeText, DateTimeOffset createdAtUtc)
    {
        Name = name;
        Email = email;
        ResumeText = resumeText;
        CreatedAtUtc = createdAtUtc;
    }

    public string Name { get; private set; }

    public string Email { get; private set; }

    public string ResumeText { get; private set; }
}
