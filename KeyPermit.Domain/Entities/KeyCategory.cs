using Ardalis.GuardClauses;
using KeyPermit.Domain.Common;

namespace KeyPermit.Domain.Entities;

public sealed class KeyCategory : AuditableEntity
{
    public string Name { get; private set; } = null!;
    private KeyCategory() { } // required by EF Core
    public KeyCategory(string name)
    {
        Name = Guard.Against.NullOrWhiteSpace(name).Trim();
    }

    public void Rename(string name)
    {
        Name = Guard.Against.NullOrWhiteSpace(name).Trim();
        MarkAsUpdated();
    }
}
