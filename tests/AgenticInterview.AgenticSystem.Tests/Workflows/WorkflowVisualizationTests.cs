using AgenticInterview.AgenticSystem.Workflows;
using Xunit;

namespace AgenticInterview.AgenticSystem.Tests.Workflows;

public class WorkflowVisualizationTests
{
    [Fact]
    public void InterviewWorkflowGraph_InitializesNodesAndEdges()
    {
        var graph = new InterviewWorkflowGraph();

        Assert.NotEmpty(graph.Nodes);
        Assert.NotEmpty(graph.Edges);
        Assert.Contains(graph.Nodes, node => node.IsStart && node.Id == "dispatcher");
        Assert.Contains(graph.Nodes, node => node.IsFanIn && node.Id == "fan_in_evaluator");
    }

    [Fact]
    public void ToMermaidString_GeneratesValidMermaidDiagram()
    {
        var graph = new InterviewWorkflowGraph();
        var mermaid = graph.ToMermaidString();

        Assert.NotNull(mermaid);
        Assert.StartsWith("flowchart TD", mermaid);
        Assert.Contains("dispatcher[\"Interview Dispatcher (Start)\"]", mermaid);
        Assert.Contains("fan_in_evaluator((\"Evaluation Barrier\"))", mermaid);
        Assert.Contains("classDef startNode", mermaid);
        Assert.Contains("classDef fanInNode", mermaid);
        Assert.Contains("classDef executorNode", mermaid);
    }

    [Fact]
    public void ToDotString_GeneratesValidGraphvizDotString()
    {
        var graph = new InterviewWorkflowGraph();
        var dot = graph.ToDotString();

        Assert.NotNull(dot);
        Assert.StartsWith("digraph Workflow {", dot);
        Assert.Contains("\"dispatcher\" [label=\"Interview Dispatcher (Start)\", fillcolor=\"#22c55e\"", dot);
        Assert.Contains("\"fan_in_evaluator\" [label=\"Evaluation Barrier\", shape=ellipse, fillcolor=\"#eab308\"", dot);
        Assert.EndsWith("}", dot.Trim());
    }
}
