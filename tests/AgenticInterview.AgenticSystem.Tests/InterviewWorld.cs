using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Hosting;
using AgenticInterview.AgenticSystem.Realtime;
using AgenticInterview.AgenticSystem.Tools;
using AgenticInterview.AgenticSystem.Workflows;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;

namespace AgenticInterview.AgenticSystem.Tests;

/// <summary>The agentic system wired up with a scripted model and mocked outer layers.</summary>
internal sealed class InterviewWorld : IDisposable
{
    private readonly ServiceProvider _provider;

    public InterviewWorld(InterviewOptions? options = null)
    {
        Options = options ?? new InterviewOptions { TechnicalQuestions = 1, BehavioralQuestions = 1 };
        Bank.Setup(bank => bank.GetQuestionsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(
        [
            new("What is a struct?", InterviewQuestionType.Theory, QuestionDifficultyLevel.Easy, "C#"),
            new("How do indexes work?", InterviewQuestionType.Theory, QuestionDifficultyLevel.Hard, "Databases"),
            new("Can you describe a mistake?", InterviewQuestionType.Behavioral, QuestionDifficultyLevel.Easy, "Ownership")
        ]);
        Resumes
            .Setup(resumes => resumes.SearchAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(["Built a compiler."]);

        var services = new ServiceCollection();
        services.AddSingleton(Sender.Object);
        services.AddSingleton<ILoggerFactory>(new LoggerFactory([new FakeLoggerProvider(Logs)]));
        services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));
        _provider = services.BuildServiceProvider();

        var wrapped = Microsoft.Extensions.Options.Options.Create(Options);
        var loggers = _provider.GetRequiredService<ILoggerFactory>();
        Broadcaster = new InterviewBroadcaster(Notifier.Object);
        ScopedSender = new ScopedSender(_provider.GetRequiredService<IServiceScopeFactory>());
        Questions = new QuestionPicker(Bank.Object);
        AgentRunner = new AgentRunner(loggers.CreateLogger<AgentRunner>());
        Agents = new InterviewAgentFactory(Model, Resumes.Object, Questions, wrapped, loggers);
        Workflows = new InterviewWorkflowFactory(Agents, Broadcaster, AgentRunner, Questions, ScopedSender, wrapped);
        Runner = new InterviewRunner(Workflows, Clock);
        Host = new InterviewHost(Blackboards, Runner, ScopedSender, Resumes.Object, wrapped, loggers.CreateLogger<InterviewHost>());
        Room = new InterviewRoom(Blackboards, Broadcaster);
    }

    public static InterviewBrief Brief { get; } = new(
        Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Ada", "Ten years of C#.", "Developer", "Build services.", new InterviewConfiguration(30, 3));

    public InterviewOptions Options { get; }

    public ScriptedChatClient Model { get; } = new();

    public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 3, 10, 9, 0, 0, TimeSpan.Zero));

    public FakeLogCollector Logs { get; } = new();

    public Mock<IQuestionBank> Bank { get; } = new();

    public Mock<IResumeSearch> Resumes { get; } = new();

    public Mock<IInterviewNotifier> Notifier { get; } = new();

    public Mock<ISender> Sender { get; } = new();

    public BlackboardStore Blackboards { get; } = new();

    public InterviewBroadcaster Broadcaster { get; }

    public ScopedSender ScopedSender { get; }

    public QuestionPicker Questions { get; }

    public AgentRunner AgentRunner { get; }

    public InterviewAgentFactory Agents { get; }

    public InterviewWorkflowFactory Workflows { get; }

    public InterviewRunner Runner { get; }

    public InterviewHost Host { get; }

    public InterviewRoom Room { get; }

    public InterviewBlackboard NewBlackboard() => new(Brief, Clock);

    public void Dispose()
    {
        Host.Dispose();
        _provider.Dispose();
    }

    /// <summary>Waits for something that happens on another thread.</summary>
    public static async Task UntilAsync(Func<bool> condition)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (!condition())
        {
            await Task.Delay(10, timeout.Token);
        }
    }
}
