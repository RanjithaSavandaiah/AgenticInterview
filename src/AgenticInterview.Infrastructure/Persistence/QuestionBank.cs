using AgenticInterview.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;

namespace AgenticInterview.Infrastructure.Persistence;

/// <summary>Reference data that only changes with a deployment, so it is read once and cached.</summary>
internal sealed class QuestionBank(IServiceScopeFactory scopes, HybridCache cache) : IQuestionBank
{
    private static readonly HybridCacheEntryOptions CacheOptions = new() { Expiration = TimeSpan.FromHours(1) };

    public async Task<IReadOnlyList<BankQuestion>> GetQuestionsAsync(CancellationToken cancellationToken = default) =>
        await cache.GetOrCreateAsync("question-bank", LoadAsync, CacheOptions, cancellationToken: cancellationToken);

    private async ValueTask<BankQuestion[]> LoadAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Questions
            .Select(question => new BankQuestion(question.Content, question.Type, question.Difficulty, question.Topic))
            .ToArrayAsync(cancellationToken);
    }
}
