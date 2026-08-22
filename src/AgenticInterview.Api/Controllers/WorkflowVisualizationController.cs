using AgenticInterview.AgenticSystem.Workflows;
using Microsoft.AspNetCore.Mvc;

namespace AgenticInterview.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkflowVisualizationController : ControllerBase
{
    // Graph topology is immutable - cache once to avoid per-request allocation
    private static readonly InterviewWorkflowGraph _graph = new();

    /// <summary>
    /// Returns the MAF Workflow topology visualization in Mermaid and Graphviz DOT formats.
    /// </summary>
    [HttpGet]
    public IActionResult GetWorkflowVisualization()
    {
        return Ok(new
        {
            MermaidDiagram = _graph.ToMermaidString(),
            DotDiagram = _graph.ToDotString(),
            Nodes = _graph.Nodes,
            Edges = _graph.Edges
        });
    }
}
