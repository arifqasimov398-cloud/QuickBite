namespace QuickBite.Api.Infrastructure.Configuration;

/// <summary>
/// Base application exception mapped cleanly to HTTP ProblemDetails responses by <see cref="GlobalExceptionHandler"/>.
/// </summary>
public abstract class AppException(string message, int statusCode, string title) : Exception(message)
{
    /// <summary>
    /// Gets the HTTP status code associated with this error.
    /// </summary>
    public int StatusCode { get; } = statusCode;

    /// <summary>
    /// Gets the short, human-readable ProblemDetails title.
    /// </summary>
    public string Title { get; } = title;
}

/// <summary>
/// Represents a client validation or business-rule input failure (HTTP 400).
/// </summary>
public sealed class BadRequestException(string message)
    : AppException(message, StatusCodes.Status400BadRequest, "Bad Request");

/// <summary>
/// Represents an authentication failure (HTTP 401).
/// </summary>
public sealed class UnauthorizedException(string message)
    : AppException(message, StatusCodes.Status401Unauthorized, "Unauthorized");

/// <summary>
/// Represents an authorization failure for an authenticated caller (HTTP 403).
/// </summary>
public sealed class ForbiddenException(string message)
    : AppException(message, StatusCodes.Status403Forbidden, "Forbidden");

/// <summary>
/// Represents a missing resource error (HTTP 404).
/// </summary>
public sealed class NotFoundException(string message)
    : AppException(message, StatusCodes.Status404NotFound, "Not Found");

/// <summary>
/// Represents a state or uniqueness conflict such as a duplicate email (HTTP 409).
/// </summary>
public sealed class ConflictException(string message)
    : AppException(message, StatusCodes.Status409Conflict, "Conflict");
