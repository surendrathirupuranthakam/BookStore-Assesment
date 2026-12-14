using BookStore.Application.Features.Catalog.SearchCatalog;
using BookStore.Application.Messaging;

namespace BookStore.Api.Endpoints;

public static class CatalogEndpoints
{
    public static IEndpointRouteBuilder MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        var catalog = app.MapGroup("/api/catalog").WithTags("Catalog");

        catalog.MapGet("/search", async (string searchTerm, ISender sender, CancellationToken ct, int maxResults = 10) =>
                TypedResults.Ok(await sender.Send(new SearchCatalogQuery(searchTerm, maxResults), ct)))
            .WithName("SearchCatalog")
            .WithSummary("Search Open Library for books to add to the store.");

        return app;
    }
}