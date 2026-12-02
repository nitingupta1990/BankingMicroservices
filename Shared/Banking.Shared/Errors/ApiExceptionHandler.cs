using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Banking.Shared.Errors;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            return false;

        var (status, title, detail) = exception switch
        {
            InvalidRequestException => (StatusCodes.Status400BadRequest, "Invalid request", exception.Message),
            ResourceNotFoundException => (StatusCodes.Status404NotFound, "Resource not found", exception.Message),
            BusinessConflictException => (StatusCodes.Status409Conflict, "Business conflict", exception.Message),
            HttpRequestException => (StatusCodes.Status502BadGateway, "Upstream service error", (string?)null),
            OperationCanceledException => (StatusCodes.Status504GatewayTimeout, "Upstream request timed out", (string?)null),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred", (string?)null)
        };

        if (status >= StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Request failed with status {StatusCode}. Trace ID: {TraceId}", status, httpContext.TraceIdentifier);
        else
            logger.LogInformation("Request rejected with status {StatusCode}. Trace ID: {TraceId}", status, httpContext.TraceIdentifier);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail
        };
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;
        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
        return true;
    }
}
