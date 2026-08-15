using AgenticInterview.AgenticSystem.Common;
using AgenticInterview.AgenticSystem.Evaluation;
using Xunit;

namespace AgenticInterview.AgenticSystem.Tests.Evaluation;

public class AgentEvaluatorFactoryTests
{
    [Theory]
    [InlineData(AgenticConstants.ModeratorAgentName, 3)]
    [InlineData(AgenticConstants.TechnicalInterviewerName, 3)]
    [InlineData(AgenticConstants.BehavioralInterviewerName, 3)]
    [InlineData(AgenticConstants.EvaluationAgentName, 3)]
    [InlineData(AgenticConstants.ProctoringAgentName, 2)]
    [InlineData(AgenticConstants.CodeExecutionAgentName, 2)]
    [InlineData(AgenticConstants.WebSearchAgentName, 2)]
    [InlineData(AgenticConstants.HrObserverAgentName, 2)]
    [InlineData("UnknownAgent", 2)]
    public void GetChecksForAgent_ReturnsConfiguredChecks(string agentName, int expectedCheckCount)
    {
        var checks = AgentEvaluatorFactory.GetChecksForAgent(agentName);

        Assert.NotNull(checks);
        Assert.Equal(expectedCheckCount, checks.Count);
    }

    [Fact]
    public void CreateForAgent_ReturnsLocalEvaluator()
    {
        var evaluator = AgentEvaluatorFactory.CreateForAgent(AgenticConstants.TechnicalInterviewerName);

        Assert.NotNull(evaluator);
        Assert.Equal("LocalEvaluator", evaluator.Name);
    }
}
