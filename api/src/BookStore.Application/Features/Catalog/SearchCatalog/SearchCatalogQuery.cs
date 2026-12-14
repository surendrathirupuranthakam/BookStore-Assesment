using BookStore.Application.Abstractions;
using BookStore.Application.Messaging;

namespace BookStore.Application.Features.Catalog.SearchCatalog;

public sealed record SearchCatalogQuery(string SearchTerm, int MaxResults = 10) : IRequest<IReadOnlyList<CatalogBook>>;