using BookStore.Domain.BookAggregate;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Abstractions;

/// <summary>Persistence port. Application composes LINQ against it; Infrastructure implements it with EF Core.</summary>
public interface IBookStoreDbContext
{
    DbSet<Book> Books { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}