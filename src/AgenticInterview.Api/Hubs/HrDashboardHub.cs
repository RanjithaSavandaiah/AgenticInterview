using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

using AgenticInterview.AgenticSystem.Common;
using AgenticInterview.AgenticSystem.Core;
using AgenticInterview.AgenticSystem.Guardrails;
using AgenticInterview.AgenticSystem.State;

namespace AgenticInterview.Api.Hubs;

public class HrDashboardHub : Hub
{
    private readonly IBlackboardManager _blackboardManager;
    private readonly AgentGuardrails _guardrails;

    public HrDashboardHub(IBlackboardManager blackboardManager, AgentGuardrails guardrails)
    {
        _blackboardManager = blackboardManager;
        _guardrails = guardrails;
    }

    public async Task SendInterviewUpdate(string sessionId, string message)
    {
        if (!Guid.TryParse(sessionId, out var sessionGuid))
            return;

        var blackboard = _blackboardManager.GetOrCreate(sessionGuid);

        // Check if this is a malpractice event
        if (message.StartsWith("[MALPRACTICE]"))
        {
            var violationType = message.Replace("[MALPRACTICE] ", "").Trim();
            await HandleMalpracticeEvent(blackboard, violationType, sessionId);
            return; // Do NOT add malpractice tags to the transcript
        }

        // Strip protocol prefixes added by the frontend
        if (message.StartsWith("[TRANSCRIPT] "))
        {
            message = message["[TRANSCRIPT] ".Length..];
        }
        else if (message.StartsWith("[CODE_SUBMIT] "))
        {
            message = message["[CODE_SUBMIT] ".Length..];
        }

        // Input guardrail: validate candidate message before it reaches the blackboard
        var guardrailResult = _guardrails.ValidateInput(message, sessionId);
        if (!guardrailResult.IsAccepted)
        {
            // Silently reject - don't tell the candidate their input was blocked
            // (this prevents them from probing the guardrail's detection patterns)
            return;
        }

        var sanitizedMessage = guardrailResult.SanitizedContent;

        // Regular candidate message - add to blackboard + transcript
        blackboard.AddMessage(new BlackboardMessage(AgenticConstants.CandidateSourceName, sanitizedMessage, DateTime.UtcNow));

        var currentTranscript = blackboard.Get<string>(AgenticConstants.CurrentTranscriptKey) ?? string.Empty;
        blackboard.Set(AgenticConstants.CurrentTranscriptKey, currentTranscript + $"\n{AgenticConstants.CandidateSourceName}: {sanitizedMessage}");
    }

    private async Task HandleMalpracticeEvent(InterviewBlackboard blackboard, string violationType, string sessionId)
    {
        // Check if already terminated
        if (blackboard.Get<string>(AgenticConstants.SessionStatusKey) == AgenticConstants.StatusTerminated)
        {
            return; // Ignore further violations once terminated
        }

        // Increment strike count
        var strikes = blackboard.Get<int>(AgenticConstants.ProctoringStrikeCountKey) + 1;
        blackboard.Set(AgenticConstants.ProctoringStrikeCountKey, strikes);

        // Increment observability metric
        AgenticInterview.AgenticSystem.Common.AgentMetrics.ProctoringViolations.Add(1,
            new System.Collections.Generic.KeyValuePair<string, object?>("violation.type", violationType));

        // Set flag for ProctoringAgent to analyze on its next cycle
        blackboard.Set(AgenticConstants.PendingMalpracticeKey, violationType);


        // Generate concise spoken warning based on strike count
        string warningMessage;
        if (strikes >= AgenticConstants.MaxProctoringStrikes)
        {
            warningMessage = "Interview terminated due to repeated proctoring violations.";
            blackboard.Set(AgenticConstants.SessionStatusKey, AgenticConstants.StatusTerminated);

            // Notify UI about status change
            await Clients.All.SendAsync("ReceiveUpdate", sessionId, System.Text.Json.JsonSerializer.Serialize(new { type = "StatusChanged", status = AgenticConstants.StatusTerminated }));

            // Add termination to transcript so agents know the session ended
            var transcript = blackboard.Get<string>(AgenticConstants.CurrentTranscriptKey) ?? string.Empty;
            blackboard.Set(AgenticConstants.CurrentTranscriptKey, transcript + $"\n[{AgenticConstants.SystemSourceName}]: Interview terminated due to {AgenticConstants.MaxProctoringStrikes} malpractice violations.");
        }
        else
        {
            var remaining = AgenticConstants.MaxProctoringStrikes - strikes;
            warningMessage = $"Warning {strikes} of {AgenticConstants.MaxProctoringStrikes}: Please stay focused on the interview window. You have {remaining} warning{(remaining == 1 ? "" : "s")} remaining.";
        }

        // Post the warning as a message from the Proctor agent - this will be automatically broadcast via BlackboardManager
        blackboard.AddMessage(new BlackboardMessage(AgenticConstants.ProctoringAgentName, warningMessage, DateTime.UtcNow));
    }

    public async Task JoinSession(string sessionId)
    {
        if (Guid.TryParse(sessionId, out var sessionGuid))
        {
            var blackboard = _blackboardManager.GetOrCreate(sessionGuid);
            var alreadyJoined = blackboard.Get<bool>(AgenticConstants.CandidateJoinedKey);
            blackboard.Set(AgenticConstants.CandidateJoinedKey, true);

            // Send welcome message only ONCE when the candidate first joins.
            if (!alreadyJoined)
            {
                var candidateName = blackboard.Get<string>(AgenticConstants.CandidateNameKey) ?? "there";
                var welcomeMessage = $"Hello {candidateName}! Welcome to your interview session. " +
                                     "I'm your AI Interviewer today. We'll start with a quick introduction before getting into technical questions. " +
                                     "To kick things off, could you tell me a little about yourself, your background, and your key technical experience?";

                // blackboard.AddMessage triggers ISessionNotifier to broadcast to all SignalR clients
                blackboard.Set(AgenticConstants.CurrentQuestionKey, "Tell me about yourself, your background, and your key technical experience.");
                blackboard.AddMessage(new BlackboardMessage(AgenticConstants.ModeratorAgentName, welcomeMessage, DateTime.UtcNow));

                var currentTranscript = blackboard.Get<string>(AgenticConstants.CurrentTranscriptKey) ?? string.Empty;
                blackboard.Set(AgenticConstants.CurrentTranscriptKey, currentTranscript + $"\n{AgenticConstants.ModeratorAgentName}: {welcomeMessage}");
            }
        }
    }
}
