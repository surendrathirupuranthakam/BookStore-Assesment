using BookStore.Domain.BookAggregate;
using BookStore.Application.Messaging;

namespace BookStore.Application.Features.Books.AddBook;

public sealed record AddBookCommand(
    string Title,
    string Author,
    string Isbn,
    int? PublishedYear,
    string? CoverUrl,
    string OpenLibraryKey,
    string? Description,
    Genre Genre,
    decimal Price,
    int Stock) : IRequest<BookDto>;