using BookStore.Application.Messaging;
using BookStore.Application.Middleware;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddScoped<ISender, Mediator>();
        services.AddSingleton(TimeProvider.System);

        var handlerInterface = typeof(IRequestHandler<,>);
        foreach (var type in assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false }))
        {
            foreach (var implemented in type.GetInterfaces()
                         .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterface))
            {
                services.AddScoped(implemented, type);
            }
        }

        services.AddScoped(typeof(IRequestMiddleware<,>), typeof(LoggingMiddleware<,>));

        return services;
    }
}
