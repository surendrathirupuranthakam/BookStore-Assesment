namespace BookStore.Application.Exceptions;

public sealed class BookAlreadyExistsException(string message) : Exception(message);