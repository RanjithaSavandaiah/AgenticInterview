using AgenticInterview.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;

namespace AgenticInterview.Infrastructure.Persistence.EntityConfigurations;

public class InterviewSessionConfiguration : IEntityTypeConfiguration<InterviewSession>
{
    public void Configure(EntityTypeBuilder<InterviewSession> builder)
    {
        builder.HasKey(session => session.Id);

        builder.OwnsOne(session => session.Configuration, configBuilder =>
        {
            configBuilder.Property(config => config.DurationMinutes).HasColumnName("DurationMinutes");
            configBuilder.Property(config => config.StartingDifficulty).HasColumnName("StartingDifficulty");
            configBuilder.Property(config => config.IsProctoringStrict).HasColumnName("IsProctoringStrict");
            configBuilder.Property(config => config.StrikeLimit).HasColumnName("StrikeLimit");
            var questionTypesComparer = new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<System.Collections.Generic.List<AgenticInterview.Domain.Enums.InterviewQuestionType>>(
                (c1, c2) => (c1 == null && c2 == null) || (c1 != null && c2 != null && c1.SequenceEqual(c2)),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList()
            );

            configBuilder.Property(config => config.AllowedQuestionTypes)
                .HasConversion(
                    questionTypes => string.Join(',', questionTypes.Select(type => type.ToString())),
                    serializedTypes => serializedTypes.Split(',', StringSplitOptions.RemoveEmptyEntries)
                          .Select(typeName => Enum.Parse<AgenticInterview.Domain.Enums.InterviewQuestionType>(typeName))
                          .ToList()
                )
                .Metadata.SetValueComparer(questionTypesComparer);
            configBuilder.Property(config => config.AllowedQuestionTypes).HasColumnName("AllowedQuestionTypes");
        });

        builder.OwnsOne(session => session.DifficultyState, stateBuilder =>
        {
            stateBuilder.Property(state => state.CurrentLevel).HasColumnName("CurrentDifficulty");
            stateBuilder.Property(state => state.RecentPerformanceAverage).HasColumnName("RecentPerformanceAverage");
            stateBuilder.Property(state => state.QuestionsAskedAtCurrentLevel).HasColumnName("QuestionsAskedAtCurrentLevel");
        });

        builder.OwnsOne(session => session.RecordingMetadata, recordingBuilder =>
        {
            recordingBuilder.Property(recording => recording.FilePath).HasColumnName("RecordingFilePath");
            recordingBuilder.Property(recording => recording.Duration).HasColumnName("RecordingDuration");
            recordingBuilder.Property(recording => recording.SizeBytes).HasColumnName("RecordingSizeBytes");
        });

        builder.OwnsOne(session => session.FinalScore, scoreBuilder =>
        {
            scoreBuilder.Property(score => score.Value).HasColumnName("FinalScore");
        });

        builder.HasMany(session => session.Questions)
               .WithOne()
               .HasForeignKey("InterviewSessionId")
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(session => session.Incidents)
               .WithOne()
               .HasForeignKey("InterviewSessionId")
               .OnDelete(DeleteBehavior.Cascade);
    }
}
