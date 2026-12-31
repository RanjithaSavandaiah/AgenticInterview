using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace AgenticInterview.Infrastructure.ArtificialIntelligence;

/// <summary>Answers every agent with plausible canned output, so the whole application runs without a model.</summary>
internal sealed class OfflineChatClient : IChatClient
{
    // Covers the structured output of every agent; each one picks the properties it knows.
    private const string StructuredAnswer =
        """
        {
          "technicalScore": 78,
          "behavioralScore": 84,
          "recommendation": "Offline evaluation. The candidate explained the fundamentals clearly and gave concrete examples.",
          "answers": [
            {
              "number": 2,
              "score": 76,
              "feedback": "Offline feedback. You answered directly and stayed on topic. A concrete number would have made the answer stronger.",
              "quote": null,
              "strongerAnswer": "Start with the result, name the most important decision, and explain what you would have done if it had failed."
            }
          ],
          "strengths": ["Answers directly"],
          "improvements": ["Support statements with numbers"],
          "practiceTopics": ["Explaining trade-offs"],
          "hasFindings": false,
          "finding": null
        }
        """;

    private static readonly string[] Questions =
    [
        "I'd like to hear more about your last project. Which part was technically the most demanding?",
        "That makes sense. How did you make sure that it kept working under load?",
        "Interesting. What would you do differently if you started again today?",
        "Okay, and how did you test it before it went live?",
        "Let's switch topics. How do you decide whether a new library is worth adding?",
        "Who else was involved in that decision, and what was your own part?",
        "Think of a bug that took you far too long to find. What was the cause in the end?",
        "Suppose the database becomes the bottleneck. Where would you look first?"
    ];

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, Answer(messages, options))));

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var response = await GetResponseAsync(messages, options, cancellationToken);
        foreach (var update in response.ToChatResponseUpdates())
        {
            yield return update;
        }
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose()
    {
    }

    private static string Answer(IEnumerable<ChatMessage> messages, ChatOptions? options)
    {
        if (options?.ResponseFormat is ChatResponseFormatJson)
        {
            return StructuredAnswer;
        }

        var asksQuestions = options?.Instructions?.Contains("end with one question", StringComparison.Ordinal) ?? false;
        return asksQuestions
            ? Questions[messages.Count(message => message.Role == ChatRole.User) % Questions.Length]
            : "The candidate communicates clearly and stays on topic. Thank you for taking part.";
    }
}

/// <summary>Bag-of-words embeddings: texts that share words are close to each other.</summary>
internal sealed class OfflineEmbeddingGenerator : IEmbeddingGenerator<string, Embedding<float>>
{
    public Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(
        IEnumerable<string> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new GeneratedEmbeddings<Embedding<float>>(values.Select(value => new Embedding<float>(Embed(value)))));

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose()
    {
    }

    private static float[] Embed(string text)
    {
        // The constant component keeps the vector away from zero, for which cosine distance is undefined.
        var vector = new float[ResumeChunk.Dimensions];
        vector[0] = 0.1f;
        foreach (var word in text.ToLowerInvariant().Split([' ', ',', '.', ';', ':', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            vector[1 + (StableHash(word) % (ResumeChunk.Dimensions - 1))]++;
        }

        return vector;
    }

    // string.GetHashCode is randomized per process, but the index outlives the process.
    private static int StableHash(string word) => word.Aggregate(17, (hash, character) => ((hash * 31) + character) & int.MaxValue);
}
