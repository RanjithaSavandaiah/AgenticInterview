using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.Domain.ValueObjects;
using Microsoft.Agents.AI.Workflows;

namespace AgenticInterview.AgenticSystem.Workflows;

public sealed class InterviewWorkflowException(string message, Exception? innerException = null)
    : Exception(message, innerException);

/// <summary>Why the workflow halted: it needs the candidate, or it is finished.</summary>
internal union WorkflowHalt(ExternalRequest, InterviewOutcome);

/// <summary>Drives the interview workflow: runs it until it needs the candidate, waits, and resumes it with the reply.</summary>
public sealed class InterviewRunner(InterviewWorkflowFactory workflows, TimeProvider clock)
{
    /// <param name="progress">Told about every workflow event, for example to show which step is running.</param>
    public async Task<InterviewDebrief?> RunAsync(
        InterviewBlackboard blackboard, CancellationToken cancellationToken, IProgress<WorkflowEvent>? progress = null)
    {
        var deadline = clock.GetUtcNow() + blackboard.Brief.Configuration.Duration;
        var workflow = workflows.Create(blackboard);

        await using var run = await InProcessExecution.RunStreamingAsync(
            workflow, new InterviewStart(), blackboard.SessionId.ToString(), cancellationToken);

        while (true)
        {
            switch (await RunUntilHaltAsync(run, progress, cancellationToken))
            {
                case InterviewOutcome outcome:
                    return outcome.Debrief;
                case ExternalRequest request:
                    var reply = await blackboard.ReadReplyAsync(deadline - clock.GetUtcNow(), cancellationToken);
                    await run.SendResponseAsync(request.CreateResponse(reply));
                    break;
            }
        }
    }

    private static async Task<WorkflowHalt> RunUntilHaltAsync(
        StreamingRun run, IProgress<WorkflowEvent>? progress, CancellationToken cancellationToken)
    {
        WorkflowHalt? halt = null;

        await foreach (var workflowEvent in run.WatchStreamAsync(blockOnPendingRequest: false, cancellationToken))
        {
            progress?.Report(workflowEvent);
            switch (workflowEvent)
            {
                case RequestInfoEvent info:
                    halt = info.Request;
                    break;
                case WorkflowOutputEvent output:
                    halt = output.As<InterviewOutcome>()!;
                    break;
                case WorkflowErrorEvent error:
                    throw new InterviewWorkflowException("The interview workflow failed.", error.Exception);
            }
        }

        cancellationToken.ThrowIfCancellationRequested();
        return halt ?? throw new InterviewWorkflowException("The interview workflow stopped without a result.");
    }
}
