namespace BookStore.Domain.BookAggregate;

public sealed record AdditionalDetails(
    string? Description,
    Genre Genre,
    decimal Price,
    int Stock);