using KeyPermit.Domain.Exceptions;

namespace KeyPermit.Application.Common.Exceptions;

public sealed class NotFoundException : BaseException
{
    public NotFoundException(string message) : base(message) { }
}