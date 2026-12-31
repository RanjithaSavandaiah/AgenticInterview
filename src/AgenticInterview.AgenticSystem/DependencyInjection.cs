using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Demo;
using AgenticInterview.AgenticSystem.Hosting;
using AgenticInterview.AgenticSystem.Realtime;
using AgenticInterview.AgenticSystem.Tools;
using AgenticInterview.AgenticSystem.Workflows;
using AgenticInterview.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace AgenticInterview.AgenticSystem;

public static class DependencyInjection
{
    public static IServiceCollection AddAgenticSystem(this IServiceCollection services)
    {
        services.AddOptions<InterviewOptions>()
            .BindConfiguration(InterviewOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddMediatR(configuration => configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        services.AddSingleton<BlackboardStore>();
        services.AddSingleton<ILiveInterviews>(provider => provider.GetRequiredService<BlackboardStore>());
        services.AddSingleton<IConversationNotifier>(provider => provider.GetRequiredService<IInterviewNotifier>());
        services.AddSingleton<InterviewBroadcaster>();
        services.AddSingleton<IInterviewRoom, InterviewRoom>();

        services.AddSingleton<QuestionPicker>();
        services.AddSingleton<AgentRunner>();
        services.AddSingleton<InterviewAgentFactory>();
        services.AddSingleton<InterviewWorkflowFactory>();
        services.AddSingleton<WorkflowDiagram>();
        services.AddSingleton<InterviewRunner>();

        services.AddOptions<DemoOptions>()
            .BindConfiguration(DemoOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddSingleton<DemoInterview>();

        services.AddSingleton<ScopedSender>();
        services.AddSingleton<ICommandSender>(provider => provider.GetRequiredService<ScopedSender>());
        services.AddSingleton<InterviewHost>();
        services.AddHostedService(provider => provider.GetRequiredService<InterviewHost>());
        services.AddHostedService<StaleInterviewSweeper>();
        return services;
    }
}
