using BookStore.Application.Exceptions;
using BookStore.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;

namespace BookStore.Api.Errors;

internal sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetails,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var status = StatusCodes.Status500InternalServerError;

        if (exception is DomainException || exception is DomainArgumentException)
        {
            status = StatusCodes.Status400BadRequest;
        }
        else if (exception is BookAlreadyExistsException)
        {
            status = StatusCodes.Status409Conflict;
        }
        else if (exception is CatalogUnavailableException)
        {
            status = StatusCodes.Status503ServiceUnavailable;
        }
        else if (exception is BookNotFoundException)
        {
            status = StatusCodes.Status404NotFound;
        }
        else if (exception is BadHttpRequestException badRequest)
        {
            status = badRequest.StatusCode;
        }

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
        }

        context.Response.StatusCode = status;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = new()
            {
                Status = status,
                Detail = status == StatusCodes.Status500InternalServerError ? null : exception.Message,
            },
        });
    }
}