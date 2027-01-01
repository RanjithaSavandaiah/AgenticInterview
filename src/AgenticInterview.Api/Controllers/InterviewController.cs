using AgenticInterview.Api.Security;
using AgenticInterview.Application.DataTransferObjects;
using AgenticInterview.Application.Features.Interviews;
using AgenticInterview.Application.Security;
using AgenticInterview.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgenticInterview.Api.Controllers;

public sealed record StartInterviewResponse(Guid SessionId);

public sealed record TerminateInterviewRequest(string Reason);

[ApiController]
[Route("api/interviews")]
public sealed class InterviewController(ISender sender) : ControllerBase
{
    private const int MaxUploadSize = (2 * DocumentUpload.MaxSizeInBytes) + (64 * 1024);

    private Requester Requester => User.ToRequester();

    /// <summary>
    /// Creates an interview from a resume and a job description. Repeating a request with the same
    /// <c>X-Idempotency-Key</c>, even in parallel, returns the first interview instead of a second one.
    /// </summary>
    [HttpPost]
    [RequestSizeLimit(MaxUploadSize)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxUploadSize)]
    public async Task<StartInterviewResponse> Start(
        IFormFile resume,
        IFormFile jobDescription,
        [FromForm] InterviewPreferences preferences,
        [FromHeader(Name = "X-Idempotency-Key")] Guid? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var command = new StartInterviewCommand(
            Requester.UserId,
            await ReadAsync(resume, cancellationToken),
            await ReadAsync(jobDescription, cancellationToken),
            preferences,
            idempotencyKey);
        return new StartInterviewResponse(await sender.Send(command, cancellationToken));
    }

    /// <summary>The interviews of the signed-in user, newest first.</summary>
    [HttpGet]
    public Task<IReadOnlyList<InterviewSummaryDto>> GetMine(CancellationToken cancellationToken) =>
        sender.Send(new GetMyInterviewsQuery(Requester.UserId), cancellationToken);
    [HttpGet("active")]
    public Task<IReadOnlyList<ActiveInterviewDto>> GetActive(CancellationToken cancellationToken) =>
        sender.Send(new GetActiveInterviewsQuery(Requester), cancellationToken);

    [HttpGet("{sessionId:guid}")]
    public Task<InterviewStatusDto> GetStatus(Guid sessionId, CancellationToken cancellationToken) =>
        sender.Send(new GetInterviewStatusQuery(sessionId, Requester), cancellationToken);

    [HttpGet("{sessionId:guid}/messages")]
    public Task<IReadOnlyList<TranscriptEntry>> GetMessages(Guid sessionId, CancellationToken cancellationToken) =>
        sender.Send(new GetInterviewMessagesQuery(sessionId, Requester), cancellationToken);

    [HttpGet("{sessionId:guid}/report")]
    [Produces("application/pdf")]
    public async Task<FileContentResult> GetReport(Guid sessionId, CancellationToken cancellationToken) =>
        File(await sender.Send(new GetInterviewReportQuery(sessionId, Requester), cancellationToken), "application/pdf", $"interview-{sessionId}.pdf");

    [HttpGet("{sessionId:guid}/debrief")]
    public Task<InterviewDebriefDto> GetDebrief(Guid sessionId, CancellationToken cancellationToken) =>
        sender.Send(new GetInterviewDebriefQuery(sessionId, Requester), cancellationToken);

    [Authorize]
    [HttpDelete("{sessionId:guid}")]
    public async Task<IActionResult> Delete(Guid sessionId, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteInterviewCommand(sessionId, Requester), cancellationToken);
        return NoContent();
    }

    [HttpPost("{sessionId:guid}/terminate")]
    public async Task<IActionResult> Terminate(Guid sessionId, TerminateInterviewRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(new TerminateInterviewCommand(sessionId, request.Reason, Requester), cancellationToken);
        return NoContent();
    }

    private static async Task<DocumentUpload> ReadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        using var content = new MemoryStream((int)file.Length);
        await file.CopyToAsync(content, cancellationToken);
        return new DocumentUpload(file.FileName, content.ToArray());
    }
}
