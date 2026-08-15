using AgenticInterview.Api.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace AgenticInterview.Api.Tests.Controllers;

public class WorkflowVisualizationControllerTests
{
    [Fact]
    public void GetWorkflowVisualization_ReturnsOkWithVisualizationData()
    {
        var controller = new WorkflowVisualizationController();

        var result = controller.GetWorkflowVisualization();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);

        var json = System.Text.Json.JsonSerializer.Serialize(okResult.Value);
        Assert.Contains("MermaidDiagram", json);
        Assert.Contains("DotDiagram", json);
        Assert.Contains("flowchart TD", json);
        Assert.Contains("digraph Workflow", json);
    }
}
