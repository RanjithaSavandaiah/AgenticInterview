namespace AgenticInterview.AgenticSystem.Agents;

/// <summary>Public description of an agent and what it can do.</summary>
/// <param name="FirstName">Only for agents that talk to the candidate.</param>
public sealed record AgentCard(string Id, string Name, string Description, IReadOnlyList<string> Skills, string? FirstName = null);

public static class AgentCatalog
{
    public static AgentCard Moderator { get; } = new(
        "moderator", "Moderator", "Welcomes the candidate and closes the interview.",
        ["introduction", "closing"],
        "Sofia");

    public static AgentCard TechnicalInterviewer { get; } = new(
        "technical-interviewer", "Technical Interviewer", "Asks technical questions and adapts the difficulty to the answers.",
        ["technical", "adaptive-difficulty", "coding", "system-design"],
        "Maya");

    public static AgentCard BehavioralInterviewer { get; } = new(
        "behavioral-interviewer", "Behavioral Interviewer", "Explores soft skills with STAR questions.",
        ["behavioral", "star-method"],
        "Daniel");

    public static AgentCard CodeReviewer { get; } = new(
        "code-reviewer", "Code Reviewer", "Reviews submitted code without running it.",
        ["coding", "static-analysis"]);

    public static AgentCard FactChecker { get; } = new(
        "fact-checker", "Fact Checker", "Flags technical claims that look wrong, for recruiters only.",
        ["technical", "fact-checking"]);

    public static AgentCard Observer { get; } = new(
        "hr-observer", "HR Observer", "Keeps a running summary of communication and demeanor for recruiters.",
        ["behavioral", "summary"]);

    public static AgentCard Proctor { get; } = new(
        "proctor", "Proctor", "Explains proctoring incidents in the context of the interview.",
        ["proctoring"]);

    public static AgentCard Evaluator { get; } = new(
        "evaluator", "Evaluator", "Scores the interview and writes the recommendation.",
        ["evaluation"]);

    public static IReadOnlyList<AgentCard> All { get; } =
        [Moderator, TechnicalInterviewer, BehavioralInterviewer, CodeReviewer, FactChecker, Observer, Proctor, Evaluator];
}
