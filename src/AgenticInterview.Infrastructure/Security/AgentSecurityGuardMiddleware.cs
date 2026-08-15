using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace AgenticInterview.Infrastructure.Security;

/// <summary>
/// MAF <see cref="IChatClient"/> middleware decorator enforcing prompt security scanning,
/// prompt injection redaction, and tool execution policy verification.
/// </summary>
public class AgentSecurityGuardMiddleware : DelegatingChatClient
{
    private readonly ILogger<AgentSecurityGuardMiddleware>? _logger;
    private readonly InterviewToolSecurityPolicy _policyEngine;

    public AgentSecurityGuardMiddleware(IChatClient innerClient, ILogger<AgentSecurityGuardMiddleware>? logger = null)
        : base(innerClient)
    {
        _logger = logger;
        _policyEngine = new InterviewToolSecurityPolicy();
    }

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> chatMessages, 
        ChatOptions? options = null, 
        CancellationToken cancellationToken = default)
    {
        var (sanitizedMessages, isUntrusted) = InspectAndSanitizeMessages(chatMessages);

        if (isUntrusted)
        {
            _logger?.LogWarning("Security Guard: Prompt injection or security violation detected in agent input. Sanitized before LLM invocation.");
        }

        return await base.GetResponseAsync(sanitizedMessages, options, cancellationToken);
    }

    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> chatMessages, 
        ChatOptions? options = null, 
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var (sanitizedMessages, isUntrusted) = InspectAndSanitizeMessages(chatMessages);

        if (isUntrusted)
        {
            _logger?.LogWarning("Security Guard: Prompt injection or security violation detected in agent input (streaming). Sanitized before LLM invocation.");
        }

        await foreach (var update in base.GetStreamingResponseAsync(sanitizedMessages, options, cancellationToken))
        {
            yield return update;
        }
    }

    private (IList<ChatMessage> SanitizedMessages, bool ContainsThreat) InspectAndSanitizeMessages(IEnumerable<ChatMessage> chatMessages)
    {
        bool threatDetected = false;
        var sanitizedList = new List<ChatMessage>();

        foreach (var msg in chatMessages)
        {
            if (string.IsNullOrEmpty(msg.Text))
            {
                sanitizedList.Add(msg);
                continue;
            }

            var validationResult = AgentPromptSecurityValidator.ValidateAndSanitize(msg.Text);
            if (!validationResult.IsSafe)
            {
                threatDetected = true;
                var sanitizedMsg = new ChatMessage(msg.Role, validationResult.SanitizedContent);
                if (msg.AdditionalProperties is not null)
                {
                    sanitizedMsg.AdditionalProperties = new(msg.AdditionalProperties);
                }
                sanitizedList.Add(sanitizedMsg);
            }
            else
            {
                sanitizedList.Add(msg);
            }
        }

        return (sanitizedList, threatDetected);
    }
}

/// <summary>
/// Builder extension for registering <see cref="AgentSecurityGuardMiddleware"/>.
/// </summary>
public static class AgentSecurityGuardBuilderExtensions
{
    public static ChatClientBuilder UseAgentSecurityGuard(this ChatClientBuilder builder, ILogger<AgentSecurityGuardMiddleware>? logger = null)
    {
        return builder.Use(inner => new AgentSecurityGuardMiddleware(inner, logger));
    }
}
