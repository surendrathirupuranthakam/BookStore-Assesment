using System.Diagnostics;
using BookStore.Application.Exceptions;
using BookStore.Application.Messaging;
using BookStore.Domain.Common;
using Microsoft.Extensions.Logging;

namespace BookStore.Application.Middleware;

public sealed class LoggingMiddleware<TRequest, TResponse>(ILogger<LoggingMiddleware<TRequest, TResponse>> logger)
    : IRequestMiddleware<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestName = typeof(TRequest).Name;

        logger.LogInformation("Processing {RequestName}", requestName);
        try
        {
            var response = await next();
            logger.LogInformation("Processed {RequestName} in {ElapsedMs} ms", requestName, stopwatch.ElapsedMilliseconds);
            return response;
        }
        catch (Exception ex) when (ex is IExpectedException or DomainException or DomainArgumentException)
        {
            logger.LogWarning("Rejected {RequestName} after {ElapsedMs} ms: {Reason}", requestName, stopwatch.ElapsedMilliseconds, ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed {RequestName} after {ElapsedMs} ms", requestName, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }
}