using AgenticInterview.Domain.Common;
using AgenticInterview.Domain.Entities;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AgenticInterview.Infrastructure.Persistence;

/// <summary>The model, and the SQLite database used for development.</summary>
public class ApplicationDbContext : DbContext, IDataProtectionKeyContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();

    public DbSet<InterviewSession> Interviews => Set<InterviewSession>();

    public DbSet<CandidateProfile> Candidates => Set<CandidateProfile>();

    public DbSet<JobDescriptionProfile> JobDescriptions => Set<JobDescriptionProfile>();

    public DbSet<QuestionBankItem> Questions => Set<QuestionBankItem>();

    /// <summary>The keys that protect session cookies. Stored here, users stay signed in across deployments.</summary>
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(32);

        // SQLite cannot compare DateTimeOffset values, so they are stored as UTC ticks.
        configurationBuilder.Properties<DateTimeOffset>().HaveConversion<UtcTicksConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Entities create their own keys. Without this, EF treats a new child of a tracked aggregate as an
        // existing row and issues an UPDATE that matches nothing.
        foreach (var entity in modelBuilder.Model.GetEntityTypes().Where(type => type.ClrType.IsAssignableTo(typeof(BaseEntity))))
        {
            modelBuilder.Entity(entity.ClrType).Property(nameof(BaseEntity.Id)).ValueGeneratedNever();
        }
    }

    private sealed class UtcTicksConverter() : ValueConverter<DateTimeOffset, long>(
        value => value.UtcTicks,
        ticks => new DateTimeOffset(ticks, TimeSpan.Zero));
}
