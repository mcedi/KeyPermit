using KeyPermit.Application.Auth;

namespace KeyPermit.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<Guid> RegisterAsync(string email, string password);
    Task<AuthUser?> CheckCredentialsAsync(string email, string password);
}