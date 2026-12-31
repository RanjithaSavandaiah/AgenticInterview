using AgenticInterview.Application.Exceptions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace AgenticInterview.AgenticSystem.Hosting;

/// <summary>Lets the agents change stored data without knowing how it is stored.</summary>
public interface ICommandSender
{
    Task SendAsync(IRequest command, CancellationToken cancellationToken);
}

/// <summary>
/// Sends commands that compete with a running interview. Every attempt gets a fresh scope, so no database
/// context lives as long as an interview, and conflicts with concurrent updates are retried.
/// </summary>
public sealed class ScopedSender(IServiceScopeFactory scopes) : ICommandSender
{
    private const int MaxAttempts = 3;

    public async Task SendAsync(IRequest command, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            await using var scope = scopes.CreateAsyncScope();
            try
            {
                await scope.ServiceProvider.GetRequiredService<ISender>().Send(command, cancellationToken);
                return;
            }
            catch (ConflictException) when (attempt < MaxAttempts)
            {
            }
        }
    }

    public async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> command, CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ISender>().Send(command, cancellationToken);
    }
}
