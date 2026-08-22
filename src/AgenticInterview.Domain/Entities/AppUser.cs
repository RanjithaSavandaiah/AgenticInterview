using System;
using AgenticInterview.Domain.Common;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Interfaces;

namespace AgenticInterview.Domain.Entities;

/// <summary>
/// Represents an authenticated user of the mock interview platform.
/// Tracks subscription tier and daily usage limits.
/// </summary>
public class AppUser : BaseEntity, IAggregateRoot
{
    public string Email { get; private set; }
    public string DisplayName { get; private set; }
    public string PasswordHash { get; private set; }
    public SubscriptionTier Tier { get; private set; }
    public DateTimeOffset? SubscriptionExpiresAt { get; private set; }

    /// <summary>
    /// Number of interviews the user has started today. Reset daily.
    /// </summary>
    public int InterviewsUsedToday { get; private set; }

    /// <summary>
    /// The date (UTC) of the last interview started. Used to reset the daily counter.
    /// </summary>
    public DateOnly LastInterviewDate { get; private set; }

    // Maximum interviews per day for free-tier users
    public const int FreeTierDailyLimit = 3;

    private AppUser()
    {
        Email = string.Empty;
        DisplayName = string.Empty;
        PasswordHash = string.Empty;
    }

    public AppUser(string email, string displayName, string passwordHash)
    {
        Email = email;
        DisplayName = displayName;
        PasswordHash = passwordHash;
        Tier = SubscriptionTier.Free;
        InterviewsUsedToday = 0;
        LastInterviewDate = DateOnly.FromDateTime(DateTime.UtcNow);
    }

    /// <summary>
    /// Checks whether the user can start a new interview based on their tier and daily usage.
    /// </summary>
    public bool CanStartInterview()
    {
        if (Tier == SubscriptionTier.Pro && HasActiveSubscription())
            return true;

        // Reset daily counter if it's a new day
        ResetDailyCounterIfNewDay();

        return InterviewsUsedToday < FreeTierDailyLimit;
    }

    /// <summary>
    /// Returns how many free interviews remain today.
    /// </summary>
    public int RemainingInterviewsToday()
    {
        if (Tier == SubscriptionTier.Pro && HasActiveSubscription())
            return int.MaxValue;

        ResetDailyCounterIfNewDay();
        return Math.Max(0, FreeTierDailyLimit - InterviewsUsedToday);
    }

    /// <summary>
    /// Records that the user started an interview. Must be called after starting a session.
    /// </summary>
    public void RecordInterviewStarted()
    {
        ResetDailyCounterIfNewDay();
        InterviewsUsedToday++;
        LastInterviewDate = DateOnly.FromDateTime(DateTime.UtcNow);
    }

    /// <summary>
    /// Upgrades the user to Pro tier.
    /// </summary>
    public void UpgradeToPro(DateTimeOffset expiresAt)
    {
        Tier = SubscriptionTier.Pro;
        SubscriptionExpiresAt = expiresAt;
        ModifiedAtUtc = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Checks if the user has an active (non-expired) subscription.
    /// Free-tier users always return true (they're on the free plan).
    /// </summary>
    public bool HasActiveSubscription()
    {
        if (Tier == SubscriptionTier.Free)
            return true; // Free is always active

        return SubscriptionExpiresAt.HasValue && SubscriptionExpiresAt.Value > DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Whether ads should be shown to this user.
    /// </summary>
    public bool ShouldShowAds()
    {
        return Tier == SubscriptionTier.Free || !HasActiveSubscription();
    }

    private void ResetDailyCounterIfNewDay()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (LastInterviewDate < today)
        {
            InterviewsUsedToday = 0;
            LastInterviewDate = today;
        }
    }
}
