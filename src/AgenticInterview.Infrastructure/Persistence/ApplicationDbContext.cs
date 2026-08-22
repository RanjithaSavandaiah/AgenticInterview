using System;
using System.Reflection;
using AgenticInterview.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgenticInterview.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<InterviewSession> InterviewSessions => Set<InterviewSession>();
    public DbSet<CandidateProfile> CandidateProfiles => Set<CandidateProfile>();
    public DbSet<JobDescriptionProfile> JobDescriptions => Set<JobDescriptionProfile>();
    public DbSet<QuestionBank> QuestionBanks => Set<QuestionBank>();
    public DbSet<QuestionBankItem> QuestionBankItems => Set<QuestionBankItem>();
    public DbSet<InterviewPlan> InterviewPlans => Set<InterviewPlan>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // AppUser configuration
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.Email).IsRequired().HasMaxLength(256);
            entity.Property(user => user.DisplayName).IsRequired().HasMaxLength(100);
            entity.Property(user => user.PasswordHash).IsRequired();
            entity.Property(user => user.Tier)
                  .HasConversion<string>()
                  .HasDefaultValue(Domain.Enums.SubscriptionTier.Free);
            entity.Property(user => user.LastInterviewDate)
                  .HasConversion(
                      dateOnly => dateOnly.ToDateTime(TimeOnly.MinValue),
                      dateTime => DateOnly.FromDateTime(dateTime));
        });
    }
}
