using AgenticInterview.Application.Abstractions;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Domain.Common;
using AgenticInterview.Domain.Entities;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.Interfaces;
using AgenticInterview.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AgenticInterview.Infrastructure.Persistence;

internal class EfRepository<T>(ApplicationDbContext context) : IRepository<T> where T : AggregateRoot
{
    protected ApplicationDbContext Context { get; } = context;

    public virtual Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Context.Set<T>().FirstOrDefaultAsync(aggregate => aggregate.Id == id, cancellationToken);

    public void Add(T aggregate) => Context.Add(aggregate);
}

internal sealed class UserRepository(ApplicationDbContext context) : EfRepository<AppUser>(context), IUserRepository
{
    public Task<AppUser?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
        Context.Users.FirstOrDefaultAsync(user => user.Email == normalizedEmail, cancellationToken);

    public void Remove(AppUser user) => Context.Remove(user);
}

internal sealed class InterviewRepository(ApplicationDbContext context)
    : EfRepository<InterviewSession>(context), IInterviewRepository
{
    public override Task<InterviewSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Context.Interviews
            .Include(session => session.Incidents)
            .AsSplitQuery()
            .FirstOrDefaultAsync(session => session.Id == id, cancellationToken);

    public Task<Guid?> FindOwnerAsync(Guid sessionId, CancellationToken cancellationToken = default) =>
        Context.Interviews
            .Where(session => session.Id == sessionId)
            .Select(session => (Guid?)session.UserId)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<Guid?> FindByRequestAsync(Guid userId, Guid requestId, CancellationToken cancellationToken = default) =>
        Context.Interviews
            .Where(session => session.UserId == userId && session.RequestId == requestId)
            .Select(session => (Guid?)session.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<InterviewDetails?> FindDetailsAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await Context.Interviews
            .AsNoTracking()
            .Include(session => session.Incidents)
            .AsSplitQuery()
            .FirstOrDefaultAsync(session => session.Id == sessionId, cancellationToken);
        if (session is null)
        {
            return null;
        }

        var candidate = await Context.Candidates.AsNoTracking()
            .FirstAsync(candidate => candidate.Id == session.CandidateProfileId, cancellationToken);
        var job = await Context.JobDescriptions.AsNoTracking()
            .FirstAsync(job => job.Id == session.JobDescriptionId, cancellationToken);
        return new InterviewDetails(session, candidate, job);
    }

    public async Task<IReadOnlyList<ActiveInterviewDto>> ListActiveAsync(CancellationToken cancellationToken = default) =>
        await (
            from session in Open(Context.Interviews)
            join candidate in Context.Candidates on session.CandidateProfileId equals candidate.Id
            join job in Context.JobDescriptions on session.JobDescriptionId equals job.Id
            orderby session.CreatedAtUtc descending
            select new ActiveInterviewDto(
                session.Id, candidate.Name, job.Title, session.Status, session.Incidents.Count, session.CreatedAtUtc))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<InterviewSession>> ListStaleAsync(DateTimeOffset createdBefore, CancellationToken cancellationToken = default) =>
        await Open(Context.Interviews)
            .Where(session => session.CreatedAtUtc < createdBefore)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<InterviewSummaryDto>> ListRecentAsync(
        Guid userId, int limit, CancellationToken cancellationToken = default) =>
        await (
            from session in Context.Interviews.AsNoTracking()
            where session.UserId == userId
            join job in Context.JobDescriptions on session.JobDescriptionId equals job.Id
            orderby session.CreatedAtUtc descending
            select new InterviewSummaryDto(
                session.Id, job.Title, session.Status, session.Configuration.Focus, session.CreatedAtUtc, session.Evaluation))
            .Take(limit)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> ListPracticeTopicsAsync(
        Guid userId, int limit, CancellationToken cancellationToken = default)
    {
        var topics = await Context.Interviews
            .Where(session => session.UserId == userId)
            .OrderByDescending(session => session.CreatedAtUtc)
            .SelectMany(session => session.LearningPoints)
            .Where(point => point.Kind == LearningPointKind.PracticeTopic)
            .Select(point => point.Text)
            .Take(limit * 2)
            .ToListAsync(cancellationToken);
        return [.. topics.Distinct(StringComparer.OrdinalIgnoreCase).Take(limit)];
    }

    public async Task<IReadOnlyList<InterviewSession>> ListCreatedBeforeAsync(
        DateTimeOffset createdBefore, int limit, CancellationToken cancellationToken = default) =>
        await Context.Interviews
            .Where(session => session.CreatedAtUtc < createdBefore)
            .OrderBy(session => session.CreatedAtUtc)
            .Take(limit)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<InterviewSession>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await Context.Interviews.Where(session => session.UserId == userId).AsSplitQuery().ToListAsync(cancellationToken);

    public async Task RemoveAsync(IReadOnlyCollection<InterviewSession> sessions, CancellationToken cancellationToken = default)
    {
        var candidateIds = sessions.Select(session => session.CandidateProfileId).ToList();
        var jobIds = sessions.Select(session => session.JobDescriptionId).ToList();

        Context.RemoveRange(sessions);
        Context.RemoveRange(await Context.Candidates.Where(candidate => candidateIds.Contains(candidate.Id)).ToListAsync(cancellationToken));
        Context.RemoveRange(await Context.JobDescriptions.Where(job => jobIds.Contains(job.Id)).ToListAsync(cancellationToken));
    }

    private static IQueryable<InterviewSession> Open(IQueryable<InterviewSession> sessions) => sessions.Where(session =>
        session.Status == InterviewSessionStatus.NotStarted || session.Status == InterviewSessionStatus.InProgress);
}
