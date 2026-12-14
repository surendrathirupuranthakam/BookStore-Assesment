using BookStore.Application.Abstractions;
using BookStore.Application.Exceptions;
using BookStore.Application.Messaging;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Features.Books.DeleteBook;

internal sealed class DeleteBookHandler(IBookStoreDbContext db) : IRequestHandler<DeleteBookCommand, Unit>
{
    public async Task<Unit> Handle(DeleteBookCommand command, CancellationToken ct)
    {
        var book = await db.Books.FirstOrDefaultAsync(book => book.Id == command.Id, ct);
        if (book is null)
        {
            throw new BookNotFoundException(command.Id);
        }

        db.Books.Remove(book);
        await db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}