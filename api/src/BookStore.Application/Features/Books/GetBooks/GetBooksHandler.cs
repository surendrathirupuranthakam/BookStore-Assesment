using BookStore.Application.Abstractions;
using BookStore.Application.Messaging;
using BookStore.Domain.BookAggregate;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Features.Books.GetBooks;

internal sealed class GetBooksHandler(IBookStoreDbContext db) : IRequestHandler<GetBooksQuery, PagedResult<BookDto>>
{
    public async Task<PagedResult<BookDto>> Handle(GetBooksQuery query, CancellationToken ct)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var books = db.Books.AsNoTracking().AsQueryable();
        if (query.Genre is not null)
        {
            books = books.Where(b => b.Genre == query.Genre);
        }

        var total = await books.CountAsync(ct);

        var items = await Sort(books, query)
            .ThenBy(b => b.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => BookDto.From(b))
            .ToListAsync(ct);

        return new PagedResult<BookDto>(items, page, pageSize, total);
    }

    private static IOrderedQueryable<Book> Sort(IQueryable<Book> books, GetBooksQuery query)
    {
        var desc = query.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);

        return query.SortBy.ToLowerInvariant() switch
        {
            "author" => desc ? books.OrderByDescending(b => b.Author) : books.OrderBy(b => b.Author),
            "price"  => desc ? books.OrderByDescending(b => b.Price)  : books.OrderBy(b => b.Price),
            _        => desc ? books.OrderByDescending(b => b.Title)  : books.OrderBy(b => b.Title),
        };
    }
}