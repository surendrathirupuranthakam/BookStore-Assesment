using BookStore.Application.Messaging;

namespace BookStore.Application.Features.Books.GetBookById;

public sealed record GetBookByIdQuery(Guid Id) : IRequest<BookDto>;