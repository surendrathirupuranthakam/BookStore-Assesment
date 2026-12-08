namespace BookStore.Domain.BookAggregate;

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
        return new Book
        {
            Title = catalogDetails.Title,
            Author = catalogDetails.Author,
            Isbn = scrubISBN(catalogDetails.Isbn),
            PublishedYear = catalogDetails.PublishedYear,
            CoverUrl = string.IsNullOrWhiteSpace(catalogDetails.CoverUrl) ? null : catalogDetails.CoverUrl.Trim(),
            OpenLibraryKey = catalogDetails.OpenLibraryKey

            Description = additionalDetails.Description,
            Genre = additionalDetails.Genre,
            Price = additionalDetails.Price,
            Stock = additionalDetails.Stock
        };
    }

    private string scrubISBN(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
        {
            return null;
        }
        var scrubbed = raw.Replace("-", "").Replace(" ", "").ToUpperInvariant();
        return scrubbed.Length == 13 || scrubbed.Length == 10 ? scrubber: null
        
    }
}