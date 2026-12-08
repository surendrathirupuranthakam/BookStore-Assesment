namespace BookStore.Domain.BookAggregate;

public sealed record CatalogDetails(
    string Title,
    string Author,
    string Isbn,
    int? PublishedYear,
    string? CoverUrl,
    string OpenLibraryKey);