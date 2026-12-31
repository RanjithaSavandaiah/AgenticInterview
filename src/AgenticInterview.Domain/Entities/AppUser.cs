using AgenticInterview.Domain.Common;
using AgenticInterview.Domain.Enums;

namespace AgenticInterview.Domain.Entities;

public sealed class AppUser : AggregateRoot
{
    public const int FreeTierDailyLimit = 3;

    private static readonly TimeSpan FreeDuration = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan ProDuration = TimeSpan.FromMinutes(60);

    public AppUser(string email, string displayName, string passwordHash, DateTimeOffset createdAtUtc)
    {
        Email = email;
        DisplayName = displayName;
        PasswordHash = passwordHash;
        CreatedAtUtc = createdAtUtc;
        LastInterviewDate = Today(createdAtUtc);
    }

    public string Email { get; private set; }

    public string DisplayName { get; private set; }

    public string PasswordHash { get; private set; }

    public UserRole Role { get; private set; }

    public SubscriptionTier Tier { get; private set; }

    public DateTimeOffset? SubscriptionExpiresAt { get; private set; }

    public int InterviewsUsedToday { get; private set; }

    public DateOnly LastInterviewDate { get; private set; }

    public bool IsPro(DateTimeOffset now) => Tier == SubscriptionTier.Pro && SubscriptionExpiresAt > now;

    /// <summary>Interviews left today, or <c>null</c> when the plan is unlimited.</summary>
    public int? RemainingInterviews(DateTimeOffset now)
    {
        if (IsPro(now))
        {
            return null;
        }

        var used = LastInterviewDate == Today(now) ? InterviewsUsedToday : 0;
        return Math.Max(0, FreeTierDailyLimit - used);
    }

    public TimeSpan InterviewDuration(DateTimeOffset now) => IsPro(now) ? ProDuration : FreeDuration;

    /// <summary>Consumes one interview from today's allowance; returns <c>false</c> when none is left.</summary>
    public bool TryUseInterview(DateTimeOffset now)
    {
        if (RemainingInterviews(now) == 0)
        {
            return false;
        }

        var today = Today(now);
        InterviewsUsedToday = LastInterviewDate == today ? InterviewsUsedToday + 1 : 1;
        LastInterviewDate = today;
        return true;
    }

    public void UpgradeToPro(DateTimeOffset expiresAt)
    {
        Tier = SubscriptionTier.Pro;
        SubscriptionExpiresAt = expiresAt;
    }

    public void AssignRole(UserRole role) => Role = role;

    private static DateOnly Today(DateTimeOffset now) => DateOnly.FromDateTime(now.UtcDateTime);
}
