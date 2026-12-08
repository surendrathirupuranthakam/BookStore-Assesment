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

    public static Book Create(CatalogDetails catalogDetails)
    {
        return new Book
        {
            Title = catalogDetails.Title,
            Author = catalogDetails.Author,
            Isbn = catalogDetails.Isbn,
            PublishedYear = catalogDetails.PublishedYear,
            CoverUrl = catalogDetails.CoverUrl,
            OpenLibraryKey = catalogDetails.OpenLibraryKey
        };
    }
}