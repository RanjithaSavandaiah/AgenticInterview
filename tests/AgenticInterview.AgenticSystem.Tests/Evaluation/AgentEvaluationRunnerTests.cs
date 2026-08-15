using System.Collections.Generic;
using System.Threading.Tasks;
using AgenticInterview.AgenticSystem.Common;
using AgenticInterview.AgenticSystem.Evaluation;
using Xunit;

namespace AgenticInterview.AgenticSystem.Tests.Evaluation;

public class AgentEvaluationRunnerTests
{
    [Fact]
    public void InterviewEvaluationReport_CalculatesMetricsCorrectly()
    {
        var summary1 = new AgentEvalSummary
        {
            AgentName = AgenticConstants.TechnicalInterviewerName,
            Passed = true,
            TotalChecks = 3,
            PassedChecks = 3,
            FailureReasons = []
        };

        var summary2 = new AgentEvalSummary
        {
            AgentName = AgenticConstants.EvaluationAgentName,
            Passed = false,
            TotalChecks = 3,
            PassedChecks = 2,
            FailureReasons = ["Tool not called"]
        };

        var report = new InterviewEvaluationReport
        {
            Timestamp = System.DateTimeOffset.UtcNow,
            AgentResults = [summary1, summary2]
        };

        Assert.False(report.AllPassed);
        Assert.Equal(6, report.TotalChecks);
        Assert.Equal(5, report.PassedChecks);
        Assert.Equal(83.33, report.PassPercentage, 2);
    }
}
