using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Security;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;

namespace AgenticInterview.Application.Tests;

internal static class TestData
{
    public static readonly DateTimeOffset Now = new(2026, 3, 10, 9, 0, 0, TimeSpan.Zero);

    public static Requester Recruiter { get; } = new(Guid.NewGuid(), UserRole.Recruiter);

    public static AppUser User() => new("ada@example.com", "Ada", "hash", Now);

    public static InterviewDetails Interview(AppUser? owner = null, bool started = true, InterviewMode mode = InterviewMode.Exam)
    {
        owner ??= User();
        var candidate = new CandidateProfile(owner.DisplayName, owner.Email, "Resume", Now);
        var job = new JobDescriptionProfile("Developer", "Job", Now);
        var session = new InterviewSession(owner.Id, candidate.Id, job.Id, new InterviewConfiguration(30, 3, Mode: mode), Now);
        if (started)
        {
            session.Start(Now);
        }

        return new InterviewDetails(session, candidate, job);
    }

    public static DocumentUpload TextFile(string name = "resume.txt") => new(name, "Some text"u8.ToArray());
}
