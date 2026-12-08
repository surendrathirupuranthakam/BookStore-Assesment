using BookStore.Application.Messaging;
using BookStore.Domain.BookAggregate;

namespace BookStore.Application.Features.Books.GetBooks;

public enum SortDirection
{
    Asc,
    Desc,
}

public sealed record GetBooksQuery(
    Genre? Genre = null,
    int Page = 1,
    int PageSize = 10,
    string SortBy = "title",
    SortDirection SortDir = SortDirection.Asc) : IRequest<PagedResult<BookDto>>;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
