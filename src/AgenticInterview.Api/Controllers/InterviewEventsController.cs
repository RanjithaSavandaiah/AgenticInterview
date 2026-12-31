using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using AgenticInterview.AgenticSystem.Blackboard;
using AgenticInterview.Api.Security;
using AgenticInterview.Application.Exceptions;
using AgenticInterview.Application.Features.Interviews;
using AgenticInterview.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AgenticInterview.Api.Controllers;

/// <summary>An event of the AG-UI protocol (https://docs.ag-ui.com/concepts/events).</summary>
public sealed record AgUiEvent(string Type)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ThreadId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RunId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MessageId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Role { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Delta { get; init; }
}

[ApiController]
[Route("api/interviews/{sessionId:guid}/events")]
public sealed class InterviewEventsController(ISender sender, BlackboardStore blackboards) : ControllerBase
{
    /// <summary>Streams a running interview to AG-UI clients, starting with everything said so far.</summary>
    [HttpGet]
    public async Task<ServerSentEventsResult<AgUiEvent>> Stream(Guid sessionId, CancellationToken cancellationToken)
    {
        var requester = User.ToRequester();
        await sender.Send(new GetInterviewStatusQuery(sessionId, requester), cancellationToken);

        var blackboard = blackboards.Find(sessionId) ?? throw new NotFoundException("This interview is not running.");
        return TypedResults.ServerSentEvents(ToEvents(blackboard, requester.IsRecruiter, cancellationToken));
    }

    private static async IAsyncEnumerable<SseItem<AgUiEvent>> ToEvents(
        InterviewBlackboard blackboard, bool includeInternal, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var id = blackboard.SessionId.ToString();
        yield return Item(new AgUiEvent("RUN_STARTED") { ThreadId = id, RunId = id });

        var position = 0;
        await foreach (var entry in blackboard.WatchAsync(cancellationToken))
        {
            var messageId = $"{id}:{position++}";
            if (entry.Audience == TranscriptAudience.Recruiters && !includeInternal)
            {
                continue;
            }

            var role = entry.IsFromCandidate ? "user" : "assistant";
            yield return Item(new AgUiEvent("TEXT_MESSAGE_START") { MessageId = messageId, Role = role });
            yield return Item(new AgUiEvent("TEXT_MESSAGE_CONTENT") { MessageId = messageId, Delta = entry.Content });
            yield return Item(new AgUiEvent("TEXT_MESSAGE_END") { MessageId = messageId });
        }

        yield return Item(new AgUiEvent("RUN_FINISHED") { ThreadId = id, RunId = id });
    }

    private static SseItem<AgUiEvent> Item(AgUiEvent agUiEvent) => new(agUiEvent);
}
