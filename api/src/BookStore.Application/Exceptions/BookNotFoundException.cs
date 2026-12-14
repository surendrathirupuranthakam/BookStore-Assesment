namespace BookStore.Application.Exceptions;

public sealed class BookNotFoundException(Guid id)
    : Exception($"Book '{id}' was not found."), IExpectedException;