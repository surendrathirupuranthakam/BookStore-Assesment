using BookStore.Application.Messaging;
using BookStore.Application.Abstractions;
using BookStore.Domain.BookAggregate;

namespace BookStore.Application.Features.Books.AddBook;

internal sealed class AddBookHandler(IBookStoreDbContext db) : IRequestHandler<AddBookCommand, BookDto>
{
    public async Task<BookDto> Handle(AddBookCommand command, CancellationToken ct)
    {
        // Domain does the scrubbing and validation
        var book = Book.Create(
            new CatalogDetails(command.Title, command.Author, command.Isbn, command.PublishedYear, command.CoverUrl, command.OpenLibraryKey),
            new AdditionalDetails(command.Description, command.Genre, command.Price, command.Stock));

        db.Books.Add(book);

        await db.SaveChangesAsync(ct);

        return BookDto.From(book);
    }
}