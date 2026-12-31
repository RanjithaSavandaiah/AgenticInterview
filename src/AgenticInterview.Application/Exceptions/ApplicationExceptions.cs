namespace AgenticInterview.Application.Exceptions;

public sealed class NotFoundException(string message) : Exception(message);

public sealed class ConflictException(string message) : Exception(message);

public sealed class ForbiddenException(string message) : Exception(message);

public sealed class InvalidCredentialsException() : Exception("The email or password is incorrect.");

public sealed class QuotaExceededException(int dailyLimit)
    : Exception($"You have used all {dailyLimit} free interviews for today.");

/// <summary>An uploaded file passed the format checks but contained nothing usable.</summary>
public sealed class UnreadableDocumentException(string message, Exception? innerException = null)
    : Exception(message, innerException);
