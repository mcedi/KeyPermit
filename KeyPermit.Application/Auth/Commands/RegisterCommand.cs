using KeyPermit.Application.Common.Interfaces;
using MediatR;

namespace KeyPermit.Application.Auth.Commands;

public record RegisterCommand(string Email, string Password) : IRequest<Guid>;

public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, Guid>
{
    private readonly IIdentityService _identityService;

    public RegisterCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();

        return await _identityService.RegisterAsync(email, request.Password);
    }
}