namespace BookStore.Application.Exceptions;

public sealed class CatalogUnavailableException(string message, Exception? inner = null)
    : Exception(message, inner), IExpectedException;