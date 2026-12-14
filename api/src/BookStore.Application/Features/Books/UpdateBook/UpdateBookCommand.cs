using BookStore.Application.Messaging;
using BookStore.Domain.BookAggregate;

namespace BookStore.Application.Features.Books.UpdateBook;

public sealed record UpdateBookCommand(Guid Id, string? Description, Genre Genre, decimal Price, int Stock) : IRequest<BookDto>;