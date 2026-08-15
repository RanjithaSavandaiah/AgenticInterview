using System.Collections.Generic;
using System.Threading.Tasks;
using AgenticInterview.Infrastructure.PromptOptimization;
using Microsoft.SemanticKernel;
using Xunit;

namespace AgenticInterview.Infrastructure.Tests.PromptOptimization;

public class InterviewPromptOptimizerTests
{
    [Fact]
    public async Task OptimizePromptAsync_WithExamples_ReturnsCompiledPromptOnFallback()
    {
        var kernel = new Kernel(); // Kernel without chat service causes fallback to compiled static prompt
        var optimizer = new InterviewPromptOptimizer(kernel);

        var basePrompt = "You are a technical interviewer.";
        var examples = new List<Example>
        {
            new() { Input = "What is dependency injection?", Output = "Dependency Injection is a design pattern..." },
            new() { Input = "Explain garbage collection.", Output = "Garbage collection automatically manages memory..." }
        };
        var metric = "Clarity and accuracy in C# answers.";

        var result = await optimizer.OptimizePromptAsync(basePrompt, examples, metric);

        Assert.NotNull(result);
        Assert.Contains(basePrompt, result);
        Assert.Contains(metric, result);
        Assert.Contains("Input: What is dependency injection?", result);
        Assert.Contains("Ideal Response: Dependency Injection is a design pattern...", result);
        Assert.Contains("Input: Explain garbage collection.", result);
    }

    [Fact]
    public async Task OptimizePromptAsync_WithEmptyExamples_ReturnsBasePromptAndMetric()
    {
        var kernel = new Kernel();
        var optimizer = new InterviewPromptOptimizer(kernel);

        var basePrompt = "You are a proctor agent.";
        var examples = new List<Example>();
        var metric = "Detect tab switching and anomalous behavior.";

        var result = await optimizer.OptimizePromptAsync(basePrompt, examples, metric);

        Assert.NotNull(result);
        Assert.Contains(basePrompt, result);
        Assert.Contains(metric, result);
    }
}
