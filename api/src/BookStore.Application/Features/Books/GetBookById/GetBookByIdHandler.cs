using BookStore.Application.Abstractions;
using BookStore.Application.Exceptions;
using BookStore.Application.Messaging;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Features.Books.GetBookById;

internal sealed class GetBookByIdHandler(IBookStoreDbContext db) : IRequestHandler<GetBookByIdQuery, BookDto>
{
    public async Task<BookDto> Handle(GetBookByIdQuery query, CancellationToken ct)
    {
        var book = await db.Books.AsNoTracking().FirstOrDefaultAsync(book => book.Id == query.Id, ct);
        if (book is null)
        {
            throw new BookNotFoundException(query.Id);
        }

        return BookDto.From(book);
    }
}