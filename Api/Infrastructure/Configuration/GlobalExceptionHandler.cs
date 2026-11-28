namespace QuickBite.Api.Infrastructure.Configuration;

/// <summary>
/// Centralizes exception-to-ProblemDetails conversion so API responses stay consistent
/// and never leak stack traces, SQL errors, or sensitive internals to clients.
/// </summary>
public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        (int statusCode, string title, string detail) = MapException(exception);

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled server exception while processing {Path}.", httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning("Request to {Path} failed with HTTP {StatusCode}: {Title}.", httpContext.Request.Path, statusCode, title);
        }

        httpContext.Response.StatusCode = statusCode;

        ProblemDetails problemDetails = new()
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }

    private static (int StatusCode, string Title, string Detail) MapException(Exception exception)
    {
        return exception switch
        {
            AppException appException => (appException.StatusCode, appException.Title, appException.Message),
            BadHttpRequestException badHttp when badHttp.StatusCode == StatusCodes.Status413PayloadTooLarge => (
                StatusCodes.Status413PayloadTooLarge,
                "Payload Too Large",
                "The request payload exceeds the maximum allowed size."),
            BadHttpRequestException badHttp when badHttp.StatusCode == StatusCodes.Status415UnsupportedMediaType => (
                StatusCodes.Status415UnsupportedMediaType,
                "Unsupported Media Type",
                "The request media type is not supported."),
            BadHttpRequestException => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "The HTTP request is malformed or contains invalid data."),
            DbUpdateException dbUpdateException when IsSqlUniqueViolation(dbUpdateException) => (
                StatusCodes.Status409Conflict,
                "Conflict",
                "A record with the same unique value already exists."),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred while processing your request.")
        };
    }

    private static bool IsSqlUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException sqlException
            && (sqlException.Number == 2601 || sqlException.Number == 2627);
    }
}
