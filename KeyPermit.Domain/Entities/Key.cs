using Ardalis.GuardClauses;
using KeyPermit.Domain.Common;
using KeyPermit.Domain.Exceptions;

namespace KeyPermit.Domain.Entities;

public sealed class Key : AuditableEntity
{
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public string? ImageUrl { get; private set; }
    public decimal Price { get; private set; }
    public string ActivationCode { get; private set; } = null!;
    public KeyCategory KeyCategory { get; private set; } = null!;
    public Guid KeyCategoryId { get; private set; }
    public Guid KeyTypeId { get; private set; }
    public KeyType KeyType { get; private set; } = null!;
    public Guid KeyPublisherId { get; private set; }
    public KeyPublisher KeyPublisher { get; private set; } = null!;
    public Guid? OwnerId { get; private set; }
    public bool IsSold => OwnerId.HasValue;

    private Key() { } // required by EF Core

    public Key(
        string name,
        string? description,
        string? imageUrl,
        decimal price,
        string activationCode,
        Guid keyCategoryId,
        Guid keyTypeId,
        Guid keyPublisherId)
    {
        Name = Guard.Against.NullOrWhiteSpace(name).Trim();
        Description = description;
        ImageUrl = imageUrl?.Trim();
        Price = Guard.Against.NegativeOrZero(price);
        ActivationCode = Guard.Against.NullOrWhiteSpace(activationCode).Trim();
        KeyCategoryId = Guard.Against.Default(keyCategoryId);
        KeyTypeId = Guard.Against.Default(keyTypeId);
        KeyPublisherId = Guard.Against.Default(keyPublisherId);
    }

    public void SellTo(Guid customerId)
    {
        Guard.Against.Default(customerId);

        if (!IsActive)
            throw new DomainException("Key is not available."); 

        if (IsSold)
            throw new DomainException("Key is already sold.");

        OwnerId = customerId;
        MarkAsUpdated();
    }
}