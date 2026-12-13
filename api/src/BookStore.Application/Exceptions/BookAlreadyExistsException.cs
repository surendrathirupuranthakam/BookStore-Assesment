namespace BookStore.Application.Exceptions;

public sealed class BookAlreadyExistsException : Exception, IExpectedException
{
    public BookAlreadyExistsException(string message)
        : base(message)
    {
    }

    public BookAlreadyExistsException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}