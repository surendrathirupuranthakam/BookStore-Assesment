using System.Net.Http.Json;
using System.Text.Json.Serialization;
using BookStore.Application.Abstractions;
using BookStore.Application.Exceptions;

namespace BookStore.Infrastructure.OpenLibrary;

internal sealed class OpenLibraryClient(HttpClient http) : IBookCatalog
{
    public async Task<IReadOnlyList<CatalogBook>> SearchAsync(string term, int limit, CancellationToken ct)
    {
        var url = $"search.json?q={Uri.EscapeDataString(term)}&fields=key,title,author_name,first_publish_year,isbn,cover_i&limit={limit}";

        SearchResponse? response;
        try
        {
            response = await http.GetFromJsonAsync<SearchResponse>(url, ct);
        }
        catch (HttpRequestException ex)
        {
            throw new CatalogUnavailableException("The book catalog is unavailable right now. Please try again.", ex);
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new CatalogUnavailableException("The book catalog timed out. Please try again.", ex);
        }

        var books = new List<CatalogBook>();
        foreach (var doc in response?.Docs ?? [])
        {
            if (doc.Key is null || doc.Title is null)
            {
                continue;
            }

            books.Add(new CatalogBook(
                doc.Key,
                doc.Title,
                doc.AuthorName?.FirstOrDefault() ?? "Unknown author",
                doc.Isbn?.FirstOrDefault(),
                doc.FirstPublishYear,
                doc.CoverI is int id ? $"https://covers.openlibrary.org/b/id/{id}-M.jpg" : null));
        }

        return books;
    }

    private sealed class SearchResponse
    {
        public List<SearchDoc>? Docs { get; set; }
    }

    private sealed class SearchDoc
    {
        public string? Key { get; set; }
        public string? Title { get; set; }
        [JsonPropertyName("author_name")] public List<string>? AuthorName { get; set; }
        [JsonPropertyName("first_publish_year")] public int? FirstPublishYear { get; set; }
        public List<string>? Isbn { get; set; }
        [JsonPropertyName("cover_i")] public int? CoverI { get; set; }
    }
}