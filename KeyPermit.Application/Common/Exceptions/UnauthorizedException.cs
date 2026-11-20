using KeyPermit.Domain.Exceptions;

namespace KeyPermit.Application.Common.Exceptions;

public sealed class UnauthorizedException : BaseException
{
    public UnauthorizedException(string message) : base(message) { }
}