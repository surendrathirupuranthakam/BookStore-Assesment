namespace BookStore.Domain.BookAggregate;

using BookStore.Domain.Common;

public class Book
{
    public string Title { get; private set; } = string.Empty;
    public string Author { get; private set; } = string.Empty;
    public string Isbn { get; private set; } = string.Empty;
    public int? PublishedYear { get; private set; }
    public string? CoverUrl { get; private set; }
    public string OpenLibraryKey { get; private set; } = string.Empty;

    public string? Description { get; private set; }
    public Genre Genre { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    private Book()
    {

    }

    public static Book Create(CatalogDetails catalogDetails, AdditionalDetails additionalDetails)
    {
        var book = new Book
        {
            Title = catalogDetails.Title,
            Author = catalogDetails.Author,
            Isbn = scrubISBN(catalogDetails.Isbn),
            PublishedYear = catalogDetails.PublishedYear,
            CoverUrl = string.IsNullOrWhiteSpace(catalogDetails.CoverUrl) ? null : catalogDetails.CoverUrl.Trim(),
            OpenLibraryKey = catalogDetails.OpenLibraryKey,

            Description = additionalDetails.Description,
            Genre = additionalDetails.Genre,
            Price = additionalDetails.Price,
            Stock = additionalDetails.Stock
        };

        return book;
    }

    private static string scrubISBN(string isbn)
    {
        var scrubbed = isbn.Replace("-", "").Replace(" ", "").ToUpperInvariant();
        return scrubbed;
    }

    private static string validate(string? value, string fieldName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainArgumentException($"'{fieldName}' cannot be null or whitespace.");
        }

        if (value.Trim().Length > maxLength)
        {
            throw new DomainArgumentException($"'{fieldName}' cannot exceed {maxLength} characters.");
        }

        return value.Trim();
    }


}