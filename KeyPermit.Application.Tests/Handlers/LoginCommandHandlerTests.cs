using KeyPermit.Application.Auth;
using KeyPermit.Application.Auth.Commands;
using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using Moq;

namespace KeyPermit.Application.Tests.Handlers;

public class LoginCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly Mock<ITokenService> _tokenService = new();
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _handler = new LoginCommandHandler(_identityService.Object, _tokenService.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsToken()
    {
        var user = new AuthUser(Guid.NewGuid(), "milica@example.com", ["Customer"]);

        _identityService
            .Setup(s => s.CheckCredentialsAsync("milica@example.com", "Password123!"))
            .ReturnsAsync(user);

        _tokenService
            .Setup(s => s.CreateToken(user.Id, user.Email, user.Roles))
            .Returns("fake-jwt-token");

        var result = await _handler.Handle(
            new LoginCommand("milica@example.com", "Password123!"), CancellationToken.None);

        Assert.Equal("fake-jwt-token", result.AccessToken);
    }

    [Fact]
    public async Task Handle_InvalidCredentials_ThrowsUnauthorized()
    {
        _identityService
            .Setup(s => s.CheckCredentialsAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync((AuthUser?)null);

        await Assert.ThrowsAsync<UnauthorizedException>(() => _handler.Handle(
            new LoginCommand("milica@example.com", "Wrong123!"), CancellationToken.None));

        _tokenService.Verify(
            s => s.CreateToken(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<IEnumerable<string>>()),
            Times.Never);
    }
}