namespace BookStore.Application.Abstractions;

public interface IBookCatalog
{
    Task<IReadOnlyList<CatalogBook>> SearchAsync(string term, int limit, CancellationToken ct);
}

public sealed record CatalogBook(
    string OpenLibraryKey,
    string Title,
    string Author,
    string? Isbn,
    int? PublishedYear,
    string? CoverUrl);