using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using AgenticInterview.AgenticSystem.Agents;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.AgenticSystem.Hosting;
using AgenticInterview.AgenticSystem.Realtime;
using AgenticInterview.AgenticSystem.Telemetry;
using AgenticInterview.AgenticSystem.Tools;
using AgenticInterview.AgenticSystem.Workflows;
using AgenticInterview.Application.Abstractions;
using AgenticInterview.Domain.Enums;
using AgenticInterview.Domain.ValueObjects;
using MediatR;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AgenticInterview.AgenticSystem.Demo;

/// <summary>
/// Conducts a scripted interview and reports what happens inside. The workflow, agents, tools, vector search and
/// telemetry are those of a real interview; only the model and the candidate are replaced, and nothing is stored.
/// </summary>
public sealed class DemoInterview(
    [FromKeyedServices(IResumeSearch.WithoutModel)] IResumeSearch resumes,
    QuestionPicker questions,
    AgentRunner agentRunner,
    IOptions<DemoOptions> options,
    TimeProvider clock,
    ILoggerFactory loggerFactory)
{
    public async IAsyncEnumerable<DemoEvent> RunAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var events = Channel.CreateUnbounded<DemoEvent>();
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var running = RunAsync(events.Writer, cancellation.Token);

        try
        {
            await foreach (var demoEvent in events.Reader.ReadAllAsync(cancellationToken))
            {
                yield return demoEvent;
            }
        }
        finally
        {
            // A visitor who leaves must not keep the interview running.
            await cancellation.CancelAsync();
            await running;
        }
    }

    private async Task RunAsync(ChannelWriter<DemoEvent> events, CancellationToken cancellationToken)
    {
        try
        {
            await ConductAsync(new Reporter(events), cancellationToken);
            events.Complete();
        }
        catch (Exception exception)
        {
            events.Complete(exception);
        }
    }

    private async Task ConductAsync(Reporter reporter, CancellationToken cancellationToken)
    {
        // Leaves the trace of the HTTP request, so that the recorder sees nothing but the interview.
        Activity.Current = null;
        using var trace = new Activity("demo").SetIdFormat(ActivityIdFormat.W3C).Start();
        using var recorder = new SpanRecorder(trace.TraceId, trace.StartTimeUtc, span => reporter.Report(span));
        using var span = InterviewTelemetry.Activities.StartActivity("demo interview");

        var brief = DemoScript.CreateBrief();
        var search = new ReportingSearch(resumes, reporter);
        try
        {
            await search.IndexAsync(brief.CandidateId, brief.ResumeText, cancellationToken);
            if (await InterviewAsync(brief, search, reporter, cancellationToken) is { } debrief)
            {
                reporter.Report(ToEvent(debrief));
            }
        }
        finally
        {
            await search.RemoveAsync(brief.CandidateId, CancellationToken.None);
        }
    }

    private async Task<InterviewDebrief?> InterviewAsync(
        InterviewBrief brief, IResumeSearch search, Reporter reporter, CancellationToken cancellationToken)
    {
        var interviewOptions = Options.Create(DemoScript.Options);
        var broadcaster = new InterviewBroadcaster(reporter);
        using var model = new ScriptedModel(brief, options.Value.ThinkingTime, clock)
            .AsBuilder()
            .UseOpenTelemetry(loggerFactory, InterviewTelemetry.SourceName)
            .Build();
        var agents = new InterviewAgentFactory(model, search, questions, interviewOptions, loggerFactory);
        var workflows = new InterviewWorkflowFactory(agents, broadcaster, agentRunner, questions, reporter, interviewOptions);

        var blackboard = new InterviewBlackboard(brief, clock);
        var answering = AnswerAsync(blackboard, broadcaster, reporter, cancellationToken);
        try
        {
            return await new InterviewRunner(workflows, clock).RunAsync(blackboard, cancellationToken, reporter);
        }
        finally
        {
            blackboard.Close();
            await answering;
        }
    }

    private static InterviewEvaluated ToEvent(InterviewDebrief debrief)
    {
        var (evaluation, answers, learningPoints) = debrief;
        return new InterviewEvaluated(
            evaluation.TechnicalScore,
            evaluation.BehavioralScore,
            evaluation.Recommendation,
            answers,
            [.. learningPoints.Where(point => point.Kind == LearningPointKind.PracticeTopic).Select(point => point.Text)]);
    }

    /// <summary>Plays the candidate, who reads the blackboard like everybody else and answers when spoken to.</summary>
    private async Task AnswerAsync(
        InterviewBlackboard blackboard, InterviewBroadcaster broadcaster, Reporter reporter, CancellationToken cancellationToken)
    {
        var turns = new Queue<CandidateTurn>(DemoScript.Candidate);
        var questionsAsked = blackboard.WatchAsync(cancellationToken)
            .Where(entry => entry.Audience == TranscriptAudience.Everyone && !entry.IsFromCandidate);

        await foreach (var _ in questionsAsked)
        {
            // The last message is the farewell, which needs no answer.
            if (!turns.TryDequeue(out var turn))
            {
                continue;
            }

            reporter.Report(new StepChanged(InterviewWorkflowFactory.Candidate.Id, IsRunning: true));
            await Task.Delay(options.Value.ThinkingTime * 3, clock, cancellationToken);
            if (turn.Violation is { } violation)
            {
                blackboard.AddIncident(new PendingIncident(Guid.NewGuid(), violation));
            }

            await broadcaster.PostAsync(blackboard, TranscriptEntry.CandidateSpeaker, turn.Answer, TranscriptAudience.Everyone, cancellationToken);
            if (turn.Code is { } code)
            {
                await broadcaster.UpdateCodeAsync(blackboard, code, cancellationToken);
            }

            reporter.Report(new StepChanged(InterviewWorkflowFactory.Candidate.Id, IsRunning: false));
            blackboard.TryReply(new CandidateReply(turn.Answer, turn.Code));
        }
    }

    /// <summary>Adapts the outputs of an interview, which normally go to SignalR and the database, to demo events.</summary>
    private sealed class Reporter(ChannelWriter<DemoEvent> events) : IConversationNotifier, ICommandSender, IProgress<WorkflowEvent>
    {
        public void Report(DemoEvent demoEvent) => events.TryWrite(demoEvent);

        public void Report(WorkflowEvent value)
        {
            switch (value)
            {
                // The candidate is a port rather than a step: it "runs" while somebody waits for an answer.
                case ExecutorEvent { ExecutorId: var id } when id == InterviewWorkflowFactory.Candidate.Id:
                    break;
                case ExecutorInvokedEvent invoked:
                    Report(new StepChanged(invoked.ExecutorId, IsRunning: true));
                    break;
                case ExecutorCompletedEvent completed:
                    Report(new StepChanged(completed.ExecutorId, IsRunning: false));
                    break;
            }
        }

        public Task MessagePostedAsync(Guid sessionId, TranscriptEntry entry, CancellationToken cancellationToken = default) =>
            ReportAsync(new MessagePosted(entry.Speaker, entry.Content, entry.Audience == TranscriptAudience.Recruiters));

        public Task CodeUpdatedAsync(Guid sessionId, string code, CancellationToken cancellationToken = default) =>
            ReportAsync(new CodeSubmitted(code));

        public Task SummaryUpdatedAsync(Guid sessionId, string summary, CancellationToken cancellationToken = default) =>
            ReportAsync(new SummaryUpdated(summary));

        /// <summary>A demo has no stored session, so there is nothing to change.</summary>
        public Task SendAsync(IRequest command, CancellationToken cancellationToken) => Task.CompletedTask;

        private Task ReportAsync(DemoEvent demoEvent)
        {
            Report(demoEvent);
            return Task.CompletedTask;
        }
    }

    private sealed class ReportingSearch(IResumeSearch inner, Reporter reporter) : IResumeSearch
    {
        public Task IndexAsync(Guid candidateId, string resumeText, CancellationToken cancellationToken = default) =>
            inner.IndexAsync(candidateId, resumeText, cancellationToken);

        public async Task<IReadOnlyList<string>> SearchAsync(Guid candidateId, string query, CancellationToken cancellationToken = default)
        {
            var passages = await inner.SearchAsync(candidateId, query, cancellationToken);
            reporter.Report(new PassagesFound(query, passages));
            return passages;
        }

        public Task RemoveAsync(Guid candidateId, CancellationToken cancellationToken = default) =>
            inner.RemoveAsync(candidateId, cancellationToken);
    }
}
