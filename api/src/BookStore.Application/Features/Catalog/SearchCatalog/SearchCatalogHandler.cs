using BookStore.Application.Abstractions;
using BookStore.Application.Messaging;
using BookStore.Domain.Common;

namespace BookStore.Application.Features.Catalog.SearchCatalog;

internal sealed class SearchCatalogHandler(IBookCatalog catalog)
    : IRequestHandler<SearchCatalogQuery, IReadOnlyList<CatalogBook>>
{
    public Task<IReadOnlyList<CatalogBook>> Handle(SearchCatalogQuery query, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            throw new DomainArgumentException("Search term is required.");
        }

        var maxResults = query.MaxResults;
        if (maxResults < 1)
        {
            maxResults = 1;
        }
        else if (maxResults > 20)
        {
            maxResults = 20;
        }

        return catalog.SearchAsync(query.SearchTerm.Trim(), maxResults, ct);
    }
}