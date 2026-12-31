using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Workflows;
using Microsoft.AspNetCore.Mvc;

namespace AgenticInterview.Api.Controllers;

public sealed record WorkflowDiagramResponse(string Mermaid, string Dot);

[ApiController]
[Route("api/agents")]
public sealed class AgentsController : ControllerBase
{
    [HttpGet]
    public IEnumerable<AgentCard> GetAll(string? skill) =>
        AgentCatalog.All.Where(card => skill is null || card.Skills.Contains(skill, StringComparer.OrdinalIgnoreCase));

    [HttpGet("{id}")]
    public ActionResult<AgentCard> Get(string id) =>
        AgentCatalog.All.FirstOrDefault(card => card.Id == id) is { } card ? card : NotFound();

    /// <summary>The interview workflow as Mermaid and Graphviz diagrams.</summary>
    [HttpGet("workflow")]
    public WorkflowDiagramResponse GetWorkflow([FromServices] WorkflowDiagram diagram) => new(diagram.Mermaid, diagram.Dot);
}
