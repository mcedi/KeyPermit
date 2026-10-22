using Ardalis.GuardClauses;
using KeyPermit.Domain.Common;
using KeyPermit.Domain.Exceptions;

namespace KeyPermit.Domain.Entities;

public sealed class Order : AuditableEntity
{
    private readonly List<OrderItem> _items = new();

    public Guid CustomerId { get; private set; }
    public decimal TotalPrice { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { } // required by EF Core

    public Order(Guid customerId, IReadOnlyCollection<Key> keys)
    {
        CustomerId = Guard.Against.Default(customerId);
        Guard.Against.NullOrEmpty(keys);

        if (keys.Any(key => !key.IsActive))
            throw new DomainException("One or more keys are not available.");

        if (keys.DistinctBy(key => key.Id).Count() != keys.Count)
            throw new DomainException("Order contains duplicate keys.");

        if (keys.Any(key => key.IsSold))
            throw new DomainException("One or more keys are already sold.");

        foreach (var key in keys)
        {
            key.SellTo(customerId);
            _items.Add(new OrderItem(key.Id, key.Price));
        }

        TotalPrice = _items.Sum(item => item.Price);
    }
}