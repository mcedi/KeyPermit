using Ardalis.GuardClauses;
using KeyPermit.Domain.Common;

namespace KeyPermit.Domain.Entities;

public sealed class KeyPublisher : AuditableEntity
{
    public string Name { get; private set; } = null!;
    private KeyPublisher() { } // required by EF Core
    public KeyPublisher(string name)
    {
        Name = Guard.Against.NullOrWhiteSpace(name).Trim();
    }

    public void Rename(string name)
    {
        Name = Guard.Against.NullOrWhiteSpace(name).Trim();
        MarkAsUpdated();
    }
}
