using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using AgenticInterview.AgenticSystem.Demo;
using AgenticInterview.Api.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgenticInterview.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/demo")]
public sealed class DemoController(DemoInterview demo) : ControllerBase
{
    /// <summary>Runs a scripted interview and streams what happens inside. The event name tells which kind of event it is.</summary>
    [HttpGet("interview")]
    [EnableRateLimiting(ApiSecurity.DemoRateLimit)]
    public ServerSentEventsResult<DemoEvent> Run(CancellationToken cancellationToken) =>
        TypedResults.ServerSentEvents(demo.RunAsync(cancellationToken).Select(ToItem));

    private static SseItem<DemoEvent> ToItem(DemoEvent demoEvent) =>
        new(demoEvent, JsonNamingPolicy.CamelCase.ConvertName(((IUnion)demoEvent).Value!.GetType().Name));
}
