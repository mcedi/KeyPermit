using Ardalis.GuardClauses;
using KeyPermit.Domain.Common;

namespace KeyPermit.Domain.Entities;

public sealed class KeyType : AuditableEntity
{
    public string Name { get; private set; } = null!;
    private KeyType() { } // required by EF Core
    public KeyType(string name)
    {
        Name = Guard.Against.NullOrWhiteSpace(name);
    }

    public void Rename(string name)
    {
        Name = Guard.Against.NullOrWhiteSpace(name);
    }
}
