using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Conversation;
using AgenticInterview.AgenticSystem.Telemetry;
using AgenticInterview.AgenticSystem.Tools;
using AgenticInterview.Application.Abstractions;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Compaction;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AgenticInterview.AgenticSystem.Agents;

/// <summary>The agents taking part in one interview.</summary>
public sealed record InterviewAgents(
    AIAgent Moderator,
    AIAgent TechnicalInterviewer,
    AIAgent BehavioralInterviewer,
    AIAgent CodeReviewer,
    AIAgent FactChecker,
    AIAgent Observer,
    AIAgent Proctor,
    AIAgent Evaluator);

/// <summary>
/// Creates the agents for one interview. Tools are bound to that interview when they are created, so a
/// manipulated model has no parameter through which it could reach another candidate's data.
/// </summary>
public sealed class InterviewAgentFactory(
    IChatClient chatClient,
    IResumeSearch resumeSearch,
    QuestionPicker questions,
    IOptions<InterviewOptions> options,
    ILoggerFactory loggerFactory)
{
    private const int MaxAttempts = 3;
    private const int MaxOutputTokens = 2_048;

    // The debrief contains a review of every answer.
    private const int MaxDebriefTokens = 8_192;

    /// <param name="questionsToAvoid">What the interviewers have asked already.</param>
    public InterviewAgents Create(InterviewBrief brief, Func<IReadOnlyList<string>>? questionsToAvoid = null) => new(
        Build(AgentCatalog.Moderator, AgentInstructions.Moderator),
        AskUntilQuestion(Build(
            AgentCatalog.TechnicalInterviewer,
            AgentInstructions.TechnicalInterviewer(brief),
            [questions.AsTool()],
            [SearchResume(brief.CandidateId)]), questionsToAvoid),
        AskUntilQuestion(Build(
            AgentCatalog.BehavioralInterviewer,
            AgentInstructions.BehavioralInterviewer(brief),
            [],
            [SearchResume(brief.CandidateId)]), questionsToAvoid),
        Build(AgentCatalog.CodeReviewer, AgentInstructions.CodeReviewer),
        Build(AgentCatalog.FactChecker, AgentInstructions.FactChecker),
        Build(AgentCatalog.Observer, AgentInstructions.Observer),
        Build(AgentCatalog.Proctor, AgentInstructions.Proctor),
        Build(AgentCatalog.Evaluator, AgentInstructions.Evaluator(brief), maxOutputTokens: MaxDebriefTokens));

    private AIAgent Build(
        AgentCard card,
        string instructions,
        IList<AITool>? tools = null,
        IEnumerable<AIContextProvider>? contextProviders = null,
        int maxOutputTokens = MaxOutputTokens)
    {
        var compaction = new CompactionProvider(
            new ContextWindowCompactionStrategy(options.Value.MaxContextTokens, maxOutputTokens),
            loggerFactory: loggerFactory);

        return chatClient
            .AsAIAgent(
                new ChatClientAgentOptions
                {
                    Id = card.Id,
                    Name = card.Name,
                    Description = card.Description,
                    ChatOptions = new ChatOptions { Instructions = instructions, Tools = tools, MaxOutputTokens = maxOutputTokens },
                    AIContextProviders = [compaction, .. contextProviders ?? []]
                },
                loggerFactory)
            .AsBuilder()
            .UseOpenTelemetry(InterviewTelemetry.SourceName)
            .Build();
    }

    /// <summary>Sends the interviewer back to work until the draft sounds like a question an interviewer would ask.</summary>
    private LoopAgent AskUntilQuestion(AIAgent interviewer, Func<IReadOnlyList<string>>? questionsToAvoid) => new(
        interviewer,
        new DelegateLoopEvaluator((context, _) => ValueTask.FromResult(
            QuestionReview.Check(context.LastResponse.Text, questionsToAvoid?.Invoke() ?? []))),
        new LoopAgentOptions { MaxIterations = MaxAttempts, NonStreamingReturnsLastResponseOnly = true },
        loggerFactory);

    private TextSearchProvider SearchResume(Guid candidateId) => new(
        async (query, cancellationToken) =>
        {
            var passages = await resumeSearch.SearchAsync(candidateId, query, cancellationToken);
            return passages.Select(passage => new TextSearchProvider.TextSearchResult { SourceName = "Resume", Text = passage });
        },
        new TextSearchProviderOptions
        {
            SearchTime = TextSearchProviderOptions.TextSearchBehavior.OnDemandFunctionCalling,
            FunctionToolName = "search_candidate_resume",
            FunctionToolDescription = "Finds passages about a topic in the candidate's resume."
        },
        loggerFactory);
}
