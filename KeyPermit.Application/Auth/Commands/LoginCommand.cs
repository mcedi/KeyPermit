using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using MediatR;

namespace KeyPermit.Application.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(IIdentityService identityService, ITokenService tokenService)
    {
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.CheckCredentialsAsync(request.Email.Trim(), request.Password);

        // Same message for wrong email and wrong password (prevents user enumeration)
        if (user is null)
            throw new UnauthorizedException("Invalid email or password.");

        var token = _tokenService.CreateToken(user.Id, user.Email, user.Roles);

        return new AuthResponse(token);
    }
}