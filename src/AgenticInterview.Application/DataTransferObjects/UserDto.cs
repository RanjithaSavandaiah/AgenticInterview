using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;

namespace AgenticInterview.Application.DataTransferObjects;

public sealed record UserDto(
    Guid Id,
    string Email,
    string DisplayName,
    UserRole Role,
    SubscriptionTier Tier,
    bool ShowAds,
    int? RemainingInterviewsToday)
{
    public static UserDto From(AppUser user, DateTimeOffset now) => new(
        user.Id,
        user.Email,
        user.DisplayName,
        user.Role,
        user.IsPro(now) ? SubscriptionTier.Pro : SubscriptionTier.Free,
        ShowAds: !user.IsPro(now),
        user.RemainingInterviews(now));
}
