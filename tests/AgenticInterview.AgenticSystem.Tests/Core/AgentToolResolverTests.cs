using System.Collections.Generic;
using AgenticInterview.AgenticSystem.AgentCards;
using AgenticInterview.AgenticSystem.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AgenticInterview.AgenticSystem.Tests.Core;

public class AgentToolResolverTests
{
    [Fact]
    public void ResolveToolsForAgent_WithRegisteredAgent_ReturnsMatchingTools()
    {
        var registry = new AgentCardRegistry();

        var card = new AgentCard
        {
            Name = "Technical Interviewer",
            Description = "Evaluates candidate technical skills",
            Skills = [new AgentSkill { Id = "ask-technical-question", Name = "Technical Evaluation", Description = "Evaluates answer" }]
        };
        registry.Register(card);

        var logger = NullLogger<AgentToolResolver>.Instance;
        var resolver = new AgentToolResolver(registry, logger);

        var services = new ServiceCollection().BuildServiceProvider();
        var tools = resolver.ResolveToolsForAgent("Technical Interviewer", NullLogger.Instance, services);

        Assert.NotNull(tools);
        Assert.NotEmpty(tools);
    }

    [Fact]
    public void ResolveToolsForAgent_WithUnknownAgent_FallsBackToAllTools()
    {
        var registry = new AgentCardRegistry();
        var logger = NullLogger<AgentToolResolver>.Instance;
        var resolver = new AgentToolResolver(registry, logger);

        var services = new ServiceCollection().BuildServiceProvider();
        var tools = resolver.ResolveToolsForAgent("Unregistered Agent", NullLogger.Instance, services);

        Assert.NotNull(tools);
        Assert.NotEmpty(tools);
    }
}
