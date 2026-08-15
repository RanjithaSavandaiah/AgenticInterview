using System.Linq;
using System.Threading.Tasks;
using AgenticInterview.AgenticSystem.Memory;
using Xunit;

namespace AgenticInterview.AgenticSystem.Tests.Memory;

public class ConversationMemoryStoreTests
{
    [Fact]
    public async Task RetrieveRelevantMemoriesAsync_WhenSessionNotExists_ReturnsEmpty()
    {
        var store = new ConversationMemoryStore();

        var results = await store.RetrieveRelevantMemoriesAsync("non-existent-session", "query text");

        Assert.Empty(results);
    }

    [Fact]
    public async Task SaveAndRetrieve_WithMatchingKeywords_ReturnsTopScoringMemories()
    {
        var store = new ConversationMemoryStore();
        var sessionId = "test-session-1";

        await store.SaveMemoryAsync(sessionId, "skill_csharp", "Candidate demonstrated expert knowledge in C# dependency injection.");
        await store.SaveMemoryAsync(sessionId, "skill_sql", "Candidate has basic understanding of SQL indexes.");
        await store.SaveMemoryAsync(sessionId, "behavioral", "Candidate communicated effectively under pressure.");

        var results = await store.RetrieveRelevantMemoriesAsync(sessionId, "tell me about C# dependency injection");

        var list = results.ToList();
        Assert.NotEmpty(list);
        Assert.Contains("C# dependency injection", list.First());
    }

    [Fact]
    public async Task RetrieveRelevantMemoriesAsync_WithNoMatchingQueryTerms_ReturnsEmpty()
    {
        var store = new ConversationMemoryStore();
        var sessionId = "test-session-2";

        await store.SaveMemoryAsync(sessionId, "key", "Candidate knows Python web scraping.");

        var results = await store.RetrieveRelevantMemoriesAsync(sessionId, "Docker Kubernetes deployment");

        Assert.Empty(results);
    }
}
