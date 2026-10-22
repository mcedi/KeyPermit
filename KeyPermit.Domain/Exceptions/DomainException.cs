namespace KeyPermit.Domain.Exceptions;

public sealed class DomainException : BaseException
{
    public DomainException(string message) : base(message) { }
}

