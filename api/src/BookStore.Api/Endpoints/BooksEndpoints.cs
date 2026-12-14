using BookStore.Application.Features.Books.GetBooks;
using BookStore.Application.Messaging;
using BookStore.Application.Features.Books.AddBook;
using BookStore.Application.Features.Books.GetBookById;
using BookStore.Application.Features.Books.DeleteBook;
using BookStore.Application.Features.Books.UpdateBook;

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

        books.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
            TypedResults.Ok(await sender.Send(new GetBookByIdQuery(id), ct)))
        .WithName("GetBookById")
        .WithSummary("Get one store book by id.");

        books.MapPost("/", async (AddBookCommand command, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(command, ct);
            return TypedResults.Created($"/api/books/{created.Id}", created);
        })
        .WithName("AddBook")
        .WithSummary("Add selected book from the catalog, appending genre, price and stock.");

        books.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new DeleteBookCommand(id), ct);
            return TypedResults.NoContent();
        })
        .WithName("DeleteBook")
        .WithSummary("Remove a book from the store.");

        books.MapPut("/{id:guid}", async (Guid id, UpdateBookCommand command, ISender sender, CancellationToken ct) =>
        TypedResults.Ok(await sender.Send(command with { Id = id }, ct)))
        .WithName("UpdateBook")
        .WithSummary("Update the store-owned fields of a book: description, genre, price and stock.");

        return app;
    }
}