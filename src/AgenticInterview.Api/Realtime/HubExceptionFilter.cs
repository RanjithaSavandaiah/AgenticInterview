using AgenticInterview.Application.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.SignalR;

namespace AgenticInterview.Api.Realtime;

/// <summary>Lets expected errors reach the caller. SignalR hides the message of every other exception.</summary>
public sealed class HubExceptionFilter : IHubFilter
{
    public async ValueTask<object?> InvokeMethodAsync(
        HubInvocationContext invocationContext, Func<HubInvocationContext, ValueTask<object?>> next)
    {
        try
        {
            return await next(invocationContext);
        }
        catch (Exception exception) when (exception is NotFoundException or ConflictException or ValidationException)
        {
            throw new HubException(exception.Message);
        }
    }
}
