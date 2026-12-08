namespace BookStore.Domain.Common;

public sealed class DomainArgumentException(string message) : ArgumentException(message);