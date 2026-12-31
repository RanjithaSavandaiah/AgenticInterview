using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using Microsoft.Extensions.AI;

namespace AgenticInterview.AgenticSystem.Demo;

internal sealed record CandidateTurn(string Answer, string? Code = null, ProctoringViolationType? Violation = null);

/// <summary>
/// The story of the demo. It is written so that every agent has something to do: the interviewer searches the
/// resume and has a draft rejected, the fact checker finds a mistake, and the proctor explains a tab switch.
/// </summary>
internal static class DemoScript
{
    public const string ResumeQuery = "payment service Kafka outbox";

    public static InterviewOptions Options { get; } = new() { TechnicalQuestions = 2, BehavioralQuestions = 1 };

    public static IReadOnlyList<CandidateTurn> Candidate { get; } =
    [
        new("Hi! I am a backend developer. For the last three years I have worked on a payment service in .NET."),
        new(
            "Then the message is published twice, so our consumers remember which ones they handled. "
            + "The order is never a problem, because Kafka guarantees it across all partitions of a topic.",
            Code: """
                public async Task HandleAsync(PaymentReceived message)
                {
                    if (await inbox.ContainsAsync(message.Id)) return;

                    await ledger.BookAsync(message.Amount);
                    await inbox.AddAsync(message.Id);
                }
                """),
        new(
            "True, both writes have to share one transaction. Otherwise a crash in between books the payment twice.",
            Violation: ProctoringViolationType.TabSwitch),
        new(
            "Our deployments took a full day. I measured where the time went, moved the slow tests into a nightly run "
            + "and showed the team the numbers. Two weeks later we were deploying several times a day.")
    ];

    public static InterviewBrief CreateBrief() => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        Guid.NewGuid(),
        "Alex",
        """
        Alex Morgan, backend developer in Oslo with eight years of professional experience in finance and logistics.
        Languages and tools: C#, .NET, SQL, PostgreSQL, Docker, Terraform and Azure. Comfortable with Angular for internal tools.
        Languages spoken: English and Norwegian fluently, some German from a year abroad in Hamburg.
        Contoso Pay, senior developer since 2023.
        Responsible for the payment service that settles two million card transactions a day.
        Moved the payment service from a nightly batch to Kafka, with an outbox table that publishes every payment event reliably.
        Wrote the runbook for the payment service and is on call every fifth week.
        Fabrikam Logistics, developer from 2018 to 2023.
        Built the parcel tracking API and reduced its response time from 900 to 80 milliseconds with better indexes and caching.
        Introduced contract tests between six teams, which ended the weekly integration meeting.
        Replaced hand-written deployment scripts with Terraform modules that three other teams now use as well.
        Education: MSc in Computer Science, University of Oslo, with a thesis on consensus in distributed databases.
        Certificates: Azure Solutions Architect Expert and Certified Kubernetes Application Developer.
        Community: organizes the monthly architecture forum, mentors two junior developers and speaks at the local .NET user group.
        Outside work: trail running, bouldering, and a small open source library for reading bank statements in ISO 20022 format.
        """,
        "Senior Backend Developer",
        "Build and operate event-driven payment services with .NET, Kafka and PostgreSQL. Lead design discussions.",
        new InterviewConfiguration(30, 3, Level: ExperienceLevel.Senior));

    /// <summary>What the model answers per agent, in this order. An agent is recognized by its instructions.</summary>
    public static IReadOnlyDictionary<string, ChatMessage[]> CreateModelAnswers(InterviewBrief brief) => new Dictionary<string, ChatMessage[]>
    {
        [AgentInstructions.TechnicalInterviewer(brief)] =
        [
            ToolCall("search_candidate_resume", new() { ["userQuestion"] = ResumeQuery }),
            ToolCall("fetch_questions", new() { ["difficulty"] = "Hard", ["topic"] = "Databases" }),
            Say("An outbox is a solid choice for a payment service."),
            Say("Hi Alex, I'm Maya. You publish payment events from an outbox table, which I find interesting. What happens if the publisher crashes after sending a message, but before marking it as sent?"),
            Say("Remembering handled messages makes sense. In your handler you book first and add to the inbox afterwards, so what happens if it crashes right after booking?")
        ],
        [AgentInstructions.BehavioralInterviewer(brief)] =
        [
            Say("Hi, I'm Daniel. A day job with that many payments sounds intense. Just one question from my side: can you tell me about a time you changed how your team works?")
        ],
        [AgentInstructions.CodeReviewer] =
        [
            Say("The duplicate check is right, but BookAsync and AddAsync are two separate writes. A crash between them books the payment again on redelivery. Both belong in one transaction.")
        ],
        [AgentInstructions.FactChecker] =
        [
            Say("""{ "hasFindings": false, "finding": null }"""),
            Say("""{ "hasFindings": true, "finding": "Kafka only guarantees the order within a partition, not across all partitions of a topic." }""")
        ],
        [AgentInstructions.Observer] =
        [
            Say("The introduction was brief and to the point. Calm and friendly."),
            Say("Explains failure scenarios in a structured way and backs them up with code."),
            Say("Accepts a hint without becoming defensive and corrects the design."),
            Say("Structured and calm. Accepts criticism, argues with measurements and gives credit to the team.")
        ],
        [AgentInstructions.Proctor] =
        [
            Say("The window lost focus once, while the candidate was explaining the correction. The answer continued without a pause, so this is a minor incident.")
        ],
        [AgentInstructions.Moderator] =
        [
            Say("Thank you, Alex, it was a pleasure talking to you. Your evaluation will be ready in a moment.")
        ],
        [AgentInstructions.Evaluator(brief)] =
        [
            Say(
                """
                {
                  "technicalScore": 82,
                  "behavioralScore": 90,
                  "recommendation": "Alex has a solid grasp of reliable messaging and corrected the missing transaction after a single hint. The claim about ordering in Kafka was wrong and is worth a follow-up question. The example of faster deployments shows initiative backed by data. Recommended for the next round.",
                  "answers": [
                    {
                      "number": 2,
                      "score": 74,
                      "feedback": "You saw at once that messages arrive twice and showed code for it. The statement about ordering was wrong: Kafka keeps the order only within a partition.",
                      "quote": "our consumers remember which ones they handled",
                      "strongerAnswer": "Then the message goes out twice, so our consumers store the IDs they have handled in the same transaction as the booking. Payments of one account share a partition key, because Kafka keeps the order only within a partition."
                    },
                    {
                      "number": 3,
                      "score": 85,
                      "feedback": "You took the hint, named the fix and explained the consequence in two sentences. You could add how you would test it.",
                      "quote": "both writes have to share one transaction",
                      "strongerAnswer": "Both writes have to share one transaction, otherwise a crash in between books the payment twice. I would prove it with a test that throws between the two writes and then delivers the message again."
                    },
                    {
                      "number": 4,
                      "score": 91,
                      "feedback": "A complete story with situation, action and a measurable result. Mention how the team reacted to make your influence clearer.",
                      "quote": "I measured where the time went",
                      "strongerAnswer": "Our deployments took a full day, which frustrated everyone. I measured where the time went and showed the numbers in our retrospective. The team agreed to move slow tests into a nightly run, and two weeks later we deployed several times a day."
                    }
                  ],
                  "strengths": ["Explains failure scenarios with code", "Backs up decisions with measurements"],
                  "improvements": ["Check claims about guarantees of a technology before relying on them"],
                  "practiceTopics": ["Ordering in Kafka", "Testing failure scenarios"]
                }
                """)
        ]
    };

    private static ChatMessage Say(string text) => new(ChatRole.Assistant, text);

    private static ChatMessage ToolCall(string name, Dictionary<string, object?> arguments) =>
        new(ChatRole.Assistant, [new FunctionCallContent(Guid.NewGuid().ToString("N"), name, arguments)]);
}
