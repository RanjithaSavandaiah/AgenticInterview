namespace AgenticInterview.Domain.Enums;

/// <summary>
/// Defines the subscription tier for a user account.
/// </summary>
public enum SubscriptionTier
{
    /// <summary>
    /// Free tier: limited interviews per day, ads shown.
    /// </summary>
    Free = 0,

    /// <summary>
    /// Pro tier: unlimited interviews, no ads, extended duration.
    /// </summary>
    Pro = 1
}
