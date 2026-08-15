using System;
using System.Collections.Generic;
using System.Text;

namespace AgenticInterview.AgenticSystem.Workflows;

/// <summary>
/// Represents a node in the agentic workflow topology.
/// </summary>
public record WorkflowNode(
    string Id,
    string DisplayName,
    bool IsStart = false,
    bool IsFanIn = false,
    string Group = "Agents"
);

/// <summary>
/// Represents a directed edge between two workflow nodes.
/// </summary>
public record WorkflowEdge(
    string SourceId,
    string TargetId,
    string? Label = null,
    bool IsConditional = false
);

/// <summary>
/// MAF Workflow graph definition modeling the multi-agent interview pipeline.
/// </summary>
public class InterviewWorkflowGraph
{
    public List<WorkflowNode> Nodes { get; } = [];
    public List<WorkflowEdge> Edges { get; } = [];

    public InterviewWorkflowGraph()
    {
        // 1. Dispatcher / Start node
        Nodes.Add(new WorkflowNode("dispatcher", "Interview Dispatcher (Start)", IsStart: true));

        // 2. Specialized Agents (Fan-Out stage)
        Nodes.Add(new WorkflowNode("moderator", "Moderator Agent", Group: "Executors"));
        Nodes.Add(new WorkflowNode("technical_interviewer", "Technical Interviewer", Group: "Executors"));
        Nodes.Add(new WorkflowNode("behavioral_interviewer", "Behavioral Interviewer", Group: "Executors"));
        Nodes.Add(new WorkflowNode("proctor", "Proctoring Guard Agent", Group: "Executors"));
        Nodes.Add(new WorkflowNode("rag_retriever", "Semantic Vector RAG", Group: "Executors"));

        // 3. Fan-In Barrier Node
        Nodes.Add(new WorkflowNode("fan_in_evaluator", "Evaluation Barrier", IsFanIn: true));

        // 4. Aggregator & Report Generation Nodes
        Nodes.Add(new WorkflowNode("evaluator", "Evaluation Aggregator Agent", Group: "Aggregator"));
        Nodes.Add(new WorkflowNode("report_generator", "PDF Report Generator", Group: "Output"));

        // Edges: Dispatcher Fan-Out to Agents
        Edges.Add(new WorkflowEdge("dispatcher", "moderator", "Start Session"));
        Edges.Add(new WorkflowEdge("dispatcher", "technical_interviewer", "Technical Phase"));
        Edges.Add(new WorkflowEdge("dispatcher", "behavioral_interviewer", "Behavioral Phase"));
        Edges.Add(new WorkflowEdge("dispatcher", "proctor", "Concurrent Monitoring", IsConditional: true));
        Edges.Add(new WorkflowEdge("dispatcher", "rag_retriever", "Resume Retrieval"));

        // Edges: Fan-In to Evaluator
        Edges.Add(new WorkflowEdge("moderator", "fan_in_evaluator"));
        Edges.Add(new WorkflowEdge("technical_interviewer", "fan_in_evaluator"));
        Edges.Add(new WorkflowEdge("behavioral_interviewer", "fan_in_evaluator"));
        Edges.Add(new WorkflowEdge("proctor", "fan_in_evaluator"));
        Edges.Add(new WorkflowEdge("rag_retriever", "fan_in_evaluator"));

        Edges.Add(new WorkflowEdge("fan_in_evaluator", "evaluator", "Synthesize Results"));
        Edges.Add(new WorkflowEdge("evaluator", "report_generator", "Final Candidate Report"));
    }
}

/// <summary>
/// Extension methods for rendering MAF Workflows into Mermaid and Graphviz DOT strings.
/// </summary>
public static class WorkflowVisualizationExtensions
{
    /// <summary>
    /// Converts the workflow graph topology into Mermaid diagram format (<c>flowchart TD</c>).
    /// </summary>
    public static string ToMermaidString(this InterviewWorkflowGraph graph)
    {
        var sb = new StringBuilder();
        sb.AppendLine("flowchart TD");

        // Define nodes
        foreach (var node in graph.Nodes)
        {
            if (node.IsStart)
            {
                sb.AppendLine($"  {node.Id}[\"{node.DisplayName}\"]");
            }
            else if (node.IsFanIn)
            {
                sb.AppendLine($"  {node.Id}((\"{node.DisplayName}\"))");
            }
            else
            {
                sb.AppendLine($"  {node.Id}[\"{node.DisplayName}\"]");
            }
        }

        // Define edges
        foreach (var edge in graph.Edges)
        {
            var arrow = edge.IsConditional ? "-.->" : "-->";
            if (!string.IsNullOrWhiteSpace(edge.Label))
            {
                sb.AppendLine($"  {edge.SourceId} {arrow}|{edge.Label}| {edge.TargetId}");
            }
            else
            {
                sb.AppendLine($"  {edge.SourceId} {arrow} {edge.TargetId}");
            }
        }

        // MAF Node Styling
        sb.AppendLine("  classDef startNode fill:#22c55e,stroke:#15803d,color:#ffffff,stroke-width:2px;");
        sb.AppendLine("  classDef fanInNode fill:#eab308,stroke:#a16207,color:#ffffff,stroke-width:2px;");
        sb.AppendLine("  classDef executorNode fill:#3b82f6,stroke:#1d4ed8,color:#ffffff,stroke-width:1px;");

        sb.AppendLine("  class dispatcher startNode;");
        sb.AppendLine("  class fan_in_evaluator fanInNode;");
        sb.AppendLine("  class moderator,technical_interviewer,behavioral_interviewer,proctor,rag_retriever,evaluator,report_generator executorNode;");

        return sb.ToString();
    }

    /// <summary>
    /// Converts the workflow graph topology into Graphviz DOT format (<c>digraph Workflow</c>).
    /// </summary>
    public static string ToDotString(this InterviewWorkflowGraph graph)
    {
        var sb = new StringBuilder();
        sb.AppendLine("digraph Workflow {");
        sb.AppendLine("  rankdir=TD;");
        sb.AppendLine("  node [shape=box, style=filled, fontname=\"Helvetica\"];");

        // Define nodes with Graphviz styling
        foreach (var node in graph.Nodes)
        {
            if (node.IsStart)
            {
                sb.AppendLine($"  \"{node.Id}\" [label=\"{node.DisplayName}\", fillcolor=\"#22c55e\", fontcolor=\"#ffffff\"];");
            }
            else if (node.IsFanIn)
            {
                sb.AppendLine($"  \"{node.Id}\" [label=\"{node.DisplayName}\", shape=ellipse, fillcolor=\"#eab308\", fontcolor=\"#ffffff\"];");
            }
            else
            {
                sb.AppendLine($"  \"{node.Id}\" [label=\"{node.DisplayName}\", fillcolor=\"#3b82f6\", fontcolor=\"#ffffff\"];");
            }
        }

        // Define edges
        foreach (var edge in graph.Edges)
        {
            var style = edge.IsConditional ? " [style=dashed" : " [style=solid";
            if (!string.IsNullOrWhiteSpace(edge.Label))
            {
                style += $", label=\"{edge.Label}\"";
            }
            style += "];";

            sb.AppendLine($"  \"{edge.SourceId}\" -> \"{edge.TargetId}\"{style}");
        }

        sb.AppendLine("}");
        return sb.ToString();
    }
}
