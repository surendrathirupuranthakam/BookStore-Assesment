using BookStore.Application.Abstractions;
using BookStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BookStore.Infrastructure.OpenLibrary;

namespace BookStore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BookStore") ?? "Data Source=bookstore.db";

        services.AddDbContext<BookStoreDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IBookStoreDbContext>(sp => sp.GetRequiredService<BookStoreDbContext>());

        services.AddHttpClient<IBookCatalog, OpenLibraryClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["OpenLibrary:BaseUrl"] ?? "https://openlibrary.org/");
            client.Timeout = TimeSpan.FromSeconds(10);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("BookStore/1.0");
        });

        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BookStoreDbContext>();
        await db.Database.MigrateAsync(cancellationToken);
    }
}