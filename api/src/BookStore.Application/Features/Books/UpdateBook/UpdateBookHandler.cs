using BookStore.Application.Abstractions;
using BookStore.Application.Exceptions;
using BookStore.Application.Messaging;
using BookStore.Domain.BookAggregate;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Features.Books.UpdateBook;

internal sealed class UpdateBookHandler(IBookStoreDbContext db) : IRequestHandler<UpdateBookCommand, BookDto>
{
    public async Task<BookDto> Handle(UpdateBookCommand command, CancellationToken ct)
    {
        var book = await db.Books.FirstOrDefaultAsync(book => book.Id == command.Id, ct);
        if (book is null)
        {
            throw new BookNotFoundException(command.Id);
        }

        book.UpdateDetails(new AdditionalDetails(command.Description, command.Genre, command.Price, command.Stock));
        await db.SaveChangesAsync(ct);
        return BookDto.From(book);
    }
}