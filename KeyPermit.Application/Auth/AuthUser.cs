namespace KeyPermit.Application.Auth;

public sealed record AuthUser(Guid Id, string Email, IReadOnlyList<string> Roles);