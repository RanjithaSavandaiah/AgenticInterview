using AgenticInterview.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenticInterview.Infrastructure.Persistence;

internal sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.HasIndex(user => user.Email).IsUnique();
        builder.Property(user => user.Email).HasMaxLength(256);
        builder.Property(user => user.DisplayName).HasMaxLength(100);

        // Parallel starts must not share one interview of the allowance. The date is needed as well: on the first
        // interview of a day the counter can keep its value.
        builder.Property(user => user.InterviewsUsedToday).IsConcurrencyToken();
        builder.Property(user => user.LastInterviewDate).IsConcurrencyToken();
    }
}

internal sealed class CandidateProfileConfiguration : IEntityTypeConfiguration<CandidateProfile>
{
    public void Configure(EntityTypeBuilder<CandidateProfile> builder)
    {
        builder.Property(candidate => candidate.Name).HasMaxLength(100);
        builder.Property(candidate => candidate.Email).HasMaxLength(256);
    }
}

internal sealed class QuestionBankItemConfiguration : IEntityTypeConfiguration<QuestionBankItem>
{
    public void Configure(EntityTypeBuilder<QuestionBankItem> builder)
    {
        builder.Property(question => question.Content).HasMaxLength(1_000);
        builder.Property(question => question.Topic).HasMaxLength(100);
    }
}

internal sealed class ProctoringIncidentConfiguration : IEntityTypeConfiguration<ProctoringIncident>
{
    public void Configure(EntityTypeBuilder<ProctoringIncident> builder) => builder.ToTable("ProctoringIncidents");
}

internal sealed class InterviewSessionConfiguration : IEntityTypeConfiguration<InterviewSession>
{
    public void Configure(EntityTypeBuilder<InterviewSession> builder)
    {
        builder.Property(session => session.Version).IsConcurrencyToken();
        builder.HasIndex(session => session.Status);
        builder.HasIndex(session => session.CreatedAtUtc);
        builder.HasIndex(session => new { session.UserId, session.CreatedAtUtc });

        // Makes starting an interview idempotent, across restarts and any number of instances.
        builder.HasIndex(session => new { session.UserId, session.RequestId }).IsUnique();

        builder.HasOne<AppUser>().WithMany().HasForeignKey(session => session.UserId);
        builder.HasOne<CandidateProfile>().WithMany().HasForeignKey(session => session.CandidateProfileId);
        builder.HasOne<JobDescriptionProfile>().WithMany().HasForeignKey(session => session.JobDescriptionId);

        builder.OwnsOne(session => session.Configuration);
        builder.Navigation(session => session.Configuration).IsRequired();
        builder.OwnsOne(session => session.Evaluation);

        builder.HasMany(session => session.Incidents).WithOne().HasForeignKey("InterviewSessionId").IsRequired();

        builder.OwnsMany(session => session.Transcript, transcript =>
        {
            transcript.ToTable("TranscriptEntries");
            transcript.Property<int>("Id");
            transcript.HasKey("Id");
        });

        builder.OwnsMany(session => session.AnswerReviews, review =>
        {
            review.ToTable("AnswerReviews");
            review.Property<int>("Id");
            review.HasKey("Id");
        });

        builder.OwnsMany(session => session.LearningPoints, point =>
        {
            point.ToTable("LearningPoints");
            point.Property<int>("Id");
            point.HasKey("Id");
        });
    }
}
