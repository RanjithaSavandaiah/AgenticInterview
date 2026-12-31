using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.Domain.ValueObjects;
using Microsoft.Agents.AI.Workflows;

namespace AgenticInterview.AgenticSystem.Workflows;

/// <summary>Diagrams rendered from the workflow that actually runs, so they cannot go stale.</summary>
public sealed class WorkflowDiagram
{
    private readonly Lazy<(string Mermaid, string Dot)> _diagrams;

    public WorkflowDiagram(InterviewWorkflowFactory factory, TimeProvider clock) => _diagrams = new(() =>
    {
        var brief = new InterviewBrief(Guid.Empty, Guid.Empty, Guid.Empty, "", "", "", "", new InterviewConfiguration(0, 0));
        var workflow = factory.Create(new InterviewBlackboard(brief, clock));
        return (workflow.ToMermaidString(), workflow.ToDotString());
    });

    public string Mermaid => _diagrams.Value.Mermaid;

    public string Dot => _diagrams.Value.Dot;
}
