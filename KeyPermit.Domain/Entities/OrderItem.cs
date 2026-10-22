using Ardalis.GuardClauses;

namespace KeyPermit.Domain.Entities;

public sealed class OrderItem
{
    public Guid KeyId { get; private set; }
    public decimal Price { get; private set; }

    private OrderItem() { } // required by EF Core

    internal OrderItem(Guid keyId, decimal price)
    {
        KeyId = Guard.Against.Default(keyId);
        Price = Guard.Against.NegativeOrZero(price);
    }
}