using Microsoft.EntityFrameworkCore;

namespace AgenticInterview.Infrastructure.Persistence;

/// <summary>The same model on PostgreSQL. A type of its own, because EF Core keeps one set of migrations per context type.</summary>
public sealed class PostgresDbContext(DbContextOptions<PostgresDbContext> options) : ApplicationDbContext(options);
