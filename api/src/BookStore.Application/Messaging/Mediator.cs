using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Application.Messaging;

/// <summary>
/// Finds the one handler registered for the request's type and wraps it in the
/// registered middleware. Middleware runs in registration order (first = outermost).
/// </summary>
internal sealed class Mediator(IServiceProvider services) : ISender
{
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // The compiler knows TResponse; the concrete request type is only known at runtime,
        // so close the generic Dispatch method over both and invoke it.
        var dispatch = typeof(Mediator)
            .GetMethod(nameof(Dispatch), BindingFlags.Instance | BindingFlags.NonPublic)!
            .MakeGenericMethod(request.GetType(), typeof(TResponse));

        return (Task<TResponse>)dispatch.Invoke(this, [request, cancellationToken])!;
    }

    private Task<TResponse> Dispatch<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
    {
        var handler = services.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

        RequestHandlerDelegate<TResponse> pipeline = () => handler.Handle(request, cancellationToken);

        foreach (var middleware in services.GetServices<IRequestMiddleware<TRequest, TResponse>>().Reverse())
        {
            var next = pipeline;
            pipeline = () => middleware.Handle(request, next, cancellationToken);
        }

        return pipeline();
    }
}