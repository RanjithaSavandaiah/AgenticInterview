using System.Threading;
using System.Threading.Tasks;
using AgenticInterview.AgenticSystem.State;
using Microsoft.Agents.AI;

namespace AgenticInterview.AgenticSystem.Agents;

public interface IAgent
{
    string Name { get; }
    string Goal { get; }
    ChatClientAgent HarnessAgent { get; }
    Task ExecuteAsync(InterviewBlackboard blackboard, CancellationToken cancellationToken = default);
}
