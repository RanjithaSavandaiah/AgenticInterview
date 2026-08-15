using System;
using System.Threading.Tasks;
using AgenticInterview.AgenticSystem.Common;
using AgenticInterview.AgenticSystem.Core;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AgenticInterview.AgenticSystem.Tests.Core;

public class SelfCorrectingLoopTests
{
    [Fact]
    public async Task ExecuteAsync_WhenValidOnFirstTry_ReturnsResultImmediately()
    {
        var options = new SelfCorrectionOptions { MaxAttempts = 3, AgentName = "TestAgent" };
        var attemptsRun = 0;

        var result = await SelfCorrectingLoop.ExecuteAsync(
            action: ctx =>
            {
                attemptsRun++;
                return Task.FromResult("Valid Response?");
            },
            validator: (res, ctx) => res.EndsWith('?') 
                ? SelfCorrectionValidationResult.Valid() 
                : SelfCorrectionValidationResult.Invalid("Must end with question mark"),
            feedbackGenerator: (res, val, ctx) => "Please add a question mark.",
            options: options,
            logger: NullLogger.Instance
        );

        Assert.Equal("Valid Response?", result);
        Assert.Equal(1, attemptsRun);
    }

    [Fact]
    public async Task ExecuteAsync_WhenFailsFirstTry_RetriesAndSucceedsOnSecondTry()
    {
        var options = new SelfCorrectionOptions { MaxAttempts = 3, AgentName = "TestAgent" };
        var attemptsRun = 0;

        var result = await SelfCorrectingLoop.ExecuteAsync(
            action: ctx =>
            {
                attemptsRun++;
                if (attemptsRun == 1) return Task.FromResult("Invalid Response");
                return Task.FromResult("Fixed Response?");
            },
            validator: (res, ctx) => res.EndsWith('?') 
                ? SelfCorrectionValidationResult.Valid() 
                : SelfCorrectionValidationResult.Invalid("Must end with question mark"),
            feedbackGenerator: (res, val, ctx) => "Please add a question mark.",
            options: options,
            logger: NullLogger.Instance
        );

        Assert.Equal("Fixed Response?", result);
        Assert.Equal(2, attemptsRun);
    }

    [Fact]
    public async Task ExecuteAsync_WhenMaxAttemptsExhausted_ReturnsLastResult()
    {
        var options = new SelfCorrectionOptions { MaxAttempts = 3, AgentName = "TestAgent" };
        var attemptsRun = 0;

        var result = await SelfCorrectingLoop.ExecuteAsync(
            action: ctx =>
            {
                attemptsRun++;
                return Task.FromResult($"Attempt {attemptsRun} Bad Response");
            },
            validator: (res, ctx) => SelfCorrectionValidationResult.Invalid("Always invalid"),
            feedbackGenerator: (res, val, ctx) => "Invalid output feedback.",
            options: options,
            logger: NullLogger.Instance
        );

        Assert.Equal("Attempt 3 Bad Response", result);
        Assert.Equal(3, attemptsRun);
    }
}
