using AgenticInterview.Application.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AgenticInterview.Api.Errors;

/// <summary>Translates application exceptions to RFC 9457 problem details. Anything unknown stays an opaque 500.</summary>
public sealed class ApiExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (Describe(exception) is not { } problem)
        {
            return false;
        }

        httpContext.Response.StatusCode = problem.Status!.Value;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = problem });
    }

    private static ProblemDetails? Describe(Exception exception) => exception switch
    {
        ValidationException validation => new ValidationProblemDetails(ToDictionary(validation))
        {
            Status = StatusCodes.Status400BadRequest,
            Detail = string.Join(' ', validation.Errors.Select(error => error.ErrorMessage))
        },
        UnreadableDocumentException => Problem(StatusCodes.Status422UnprocessableEntity, "Unreadable document", exception),
        InvalidCredentialsException => Problem(StatusCodes.Status401Unauthorized, "Sign-in failed", exception),
        QuotaExceededException => Problem(StatusCodes.Status402PaymentRequired, "Daily limit reached", exception),
        ForbiddenException => Problem(StatusCodes.Status403Forbidden, "Forbidden", exception),
        NotFoundException => Problem(StatusCodes.Status404NotFound, "Not found", exception),
        ConflictException => Problem(StatusCodes.Status409Conflict, "Conflict", exception),
        _ => null
    };

    private static ProblemDetails Problem(int status, string title, Exception exception) =>
        new() { Status = status, Title = title, Detail = exception.Message };

    private static Dictionary<string, string[]> ToDictionary(ValidationException exception) => exception.Errors
        .GroupBy(error => error.PropertyName)
        .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
}
