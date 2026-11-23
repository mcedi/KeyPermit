using FluentValidation;
using FluentValidation.Results;
using KeyPermit.Application.Auth;
using KeyPermit.Application.Common;
using KeyPermit.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace KeyPermit.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Guid> RegisterAsync(string email, string password)
    {
        var user = new ApplicationUser { UserName = email, Email = email };

        // Identity hashes the password and checks password rules
        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
            throw new ValidationException(result.Errors
                .Where(e => e.Code != "DuplicateUserName")
                .Select(e => new ValidationFailure(
                    e.Code.StartsWith("Password") ? "Password" : "Email",
                    e.Description)));

        // Every new user is a Customer; admins are created only by seed
        await _userManager.AddToRoleAsync(user, Roles.Customer);

        return user.Id;
    }

    public async Task<AuthUser?> CheckCredentialsAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null || !await _userManager.CheckPasswordAsync(user, password))
            return null;

        var roles = await _userManager.GetRolesAsync(user);

        return new AuthUser(user.Id, user.Email!, roles.ToList());
    }
}