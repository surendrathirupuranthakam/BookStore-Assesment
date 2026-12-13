using BookStore.Application.Messaging;
using BookStore.Application.Abstractions;
using BookStore.Domain.BookAggregate;
using Microsoft.EntityFrameworkCore;
using BookStore.Application.Exceptions;

namespace BookStore.Application.Features.Books.AddBook;

internal sealed class AddBookHandler(IBookStoreDbContext db) : IRequestHandler<AddBookCommand, BookDto>
{
    public async Task<BookDto> Handle(AddBookCommand command, CancellationToken ct)
    {
        // Domain does the scrubbing and validation
        var book = Book.Create(
            new CatalogDetails(command.Title, command.Author, command.Isbn, command.PublishedYear, command.CoverUrl, command.OpenLibraryKey),
            new AdditionalDetails(command.Description, command.Genre, command.Price, command.Stock));

        var isDuplicate = await db.Books.AnyAsync(
            b => b.OpenLibraryKey == book.OpenLibraryKey || b.Isbn == book.Isbn, ct);

        if (isDuplicate)
        {
            throw new BookAlreadyExistsException($"A book with key '{book.OpenLibraryKey}' or ISBN '{book.Isbn}' already exists.");
        }

        db.Books.Add(book);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            throw new BookAlreadyExistsException($"Database constraint violation: A book with key '{book.OpenLibraryKey}' or ISBN '{book.Isbn}' already exists.");
        }

        return BookDto.From(book);
    }
}