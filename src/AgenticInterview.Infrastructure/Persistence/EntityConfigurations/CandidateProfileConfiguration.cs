using System;
using AgenticInterview.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenticInterview.Infrastructure.Persistence.EntityConfigurations;

public class CandidateProfileConfiguration : IEntityTypeConfiguration<CandidateProfile>
{
    public void Configure(EntityTypeBuilder<CandidateProfile> builder)
    {
        builder.HasKey(candidate => candidate.Id);

        builder.OwnsMany(candidate => candidate.Skills, skillBuilder =>
        {
            skillBuilder.ToTable("CandidateSkills");
            skillBuilder.Property<Guid>("Id").ValueGeneratedOnAdd();
            skillBuilder.HasKey("Id");
            skillBuilder.Property(skill => skill.Name).HasColumnName("Name");
            skillBuilder.Property(skill => skill.AssessedProficiencyLevel).HasColumnName("ProficiencyLevel");
            skillBuilder.Property(skill => skill.Score).HasColumnName("Score");
        });
    }
}
