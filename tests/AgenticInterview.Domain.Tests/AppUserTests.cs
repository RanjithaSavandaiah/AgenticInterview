using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;

namespace AgenticInterview.Domain.Tests;

public sealed class AppUserTests
{
    private static readonly DateTimeOffset Now = new(2026, 3, 10, 9, 0, 0, TimeSpan.Zero);

    private readonly AppUser _user = new("ada@example.com", "Ada", "hash", Now);

    [Fact]
    public void A_new_user_is_a_candidate_on_the_free_plan()
    {
        Assert.Equal(UserRole.Candidate, _user.Role);
        Assert.Equal(SubscriptionTier.Free, _user.Tier);
        Assert.Equal(AppUser.FreeTierDailyLimit, _user.RemainingInterviews(Now));
        Assert.Equal(TimeSpan.FromMinutes(30), _user.InterviewDuration(Now));
    }

    [Fact]
    public void The_free_plan_stops_at_the_daily_limit()
    {
        for (var i = 0; i < AppUser.FreeTierDailyLimit; i++)
        {
            Assert.True(_user.TryUseInterview(Now));
        }

        Assert.False(_user.TryUseInterview(Now));
        Assert.Equal(0, _user.RemainingInterviews(Now));
        Assert.Equal(AppUser.FreeTierDailyLimit, _user.InterviewsUsedToday);
    }

    [Fact]
    public void The_allowance_is_renewed_the_next_day()
    {
        _user.TryUseInterview(Now);
        _user.TryUseInterview(Now);

        var tomorrow = Now.AddDays(1);
        Assert.Equal(AppUser.FreeTierDailyLimit, _user.RemainingInterviews(tomorrow));

        Assert.True(_user.TryUseInterview(tomorrow));
        Assert.Equal(1, _user.InterviewsUsedToday);
        Assert.Equal(new DateOnly(2026, 3, 11), _user.LastInterviewDate);
    }

    [Fact]
    public void Pro_is_unlimited_until_it_expires()
    {
        _user.UpgradeToPro(Now.AddDays(1));

        for (var i = 0; i < 10; i++)
        {
            Assert.True(_user.TryUseInterview(Now));
        }

        Assert.True(_user.IsPro(Now));
        Assert.Null(_user.RemainingInterviews(Now));
        Assert.Equal(TimeSpan.FromMinutes(60), _user.InterviewDuration(Now));

        Assert.False(_user.IsPro(Now.AddDays(1)));
        Assert.Equal(0, _user.RemainingInterviews(Now) ?? 0);
    }

    [Fact]
    public void Roles_can_be_assigned()
    {
        _user.AssignRole(UserRole.Recruiter);

        Assert.Equal(UserRole.Recruiter, _user.Role);
    }
}
