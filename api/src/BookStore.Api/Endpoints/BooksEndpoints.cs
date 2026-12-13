using BookStore.Application.Features.Books.GetBooks;
using BookStore.Application.Messaging;

namespace BookStore.Api.Endpoints;

public static class BooksEndpoints
{
    public static IEndpointRouteBuilder MapBooksEndpoints(this IEndpointRouteBuilder app)
    {
        var books = app.MapGroup("/api/books").WithTags("Books");

        books.MapGet("/", async ([AsParameters] GetBooksQuery query, ISender sender, CancellationToken ct) =>
                TypedResults.Ok(await sender.Send(query, ct)))
            .WithName("GetBooks")
            .WithSummary("List store books with genre filter, paging and sorting.");

        return app;
    }
}