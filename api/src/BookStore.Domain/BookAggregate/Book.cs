namespace BookStore.Domain.BookAggregate;

using BookStore.Domain.Common;

public class Book
{
    public Guid Id { get; private set; }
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
            Id = Guid.NewGuid(),
            Title = validate(catalogDetails.Title, nameof(catalogDetails.Title), 500),
            Author = validate(catalogDetails.Author, nameof(catalogDetails.Author), 200),
            Isbn = scrubISBN(catalogDetails.Isbn),
            PublishedYear = catalogDetails.PublishedYear,
            CoverUrl = string.IsNullOrWhiteSpace(catalogDetails.CoverUrl) ? null : catalogDetails.CoverUrl.Trim(),
            OpenLibraryKey = validate(catalogDetails.OpenLibraryKey, nameof(catalogDetails.OpenLibraryKey), 100),           
        };

        validate(additionalDetails);
        book.addAdditionalDetails(additionalDetails);
        return book;
    }

    public void UpdateDetails(AdditionalDetails additionalDetails)
    {
        validate(additionalDetails);
        addAdditionalDetails(additionalDetails);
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

    private static void validate(AdditionalDetails additionalDetails)
    {
        if (additionalDetails.Price < 0)
        {
            throw new DomainException("'Price' cannot be negative.");
        }

        if (!Enum.IsDefined(additionalDetails.Genre))
        {
            throw new DomainException($"Undefined genre '{additionalDetails.Genre}'.");
        }

        if (additionalDetails.Stock < 0)
        {
            throw new DomainException("'Stock' cannot be negative.");
        }
    }

    private void addAdditionalDetails(AdditionalDetails additionalDetails)
    {
        Description = additionalDetails.Description;
        Genre = additionalDetails.Genre;
        Price = additionalDetails.Price;
        Stock = additionalDetails.Stock;
    }


}