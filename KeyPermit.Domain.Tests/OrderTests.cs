using KeyPermit.Domain.Entities;
using KeyPermit.Domain.Exceptions;

namespace KeyPermit.Domain.Tests;

public class OrderTests
{
    private static Key CreateKey(decimal price) =>
        new("Test key", null, null, price, $"CODE-{Guid.NewGuid()}", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

    [Fact]
    public void Constructor_WithValidKeys_CreatesItemsAndTotalPrice()
    {
        var keys = new List<Key> { CreateKey(10m), CreateKey(15.50m) };

        var order = new Order(Guid.NewGuid(), keys);

        Assert.Equal(2, order.Items.Count);
        Assert.Equal(25.50m, order.TotalPrice);
    }

    [Fact]
    public void Constructor_SellsAllKeysToCustomer()
    {
        var customerId = Guid.NewGuid();
        var keys = new List<Key> { CreateKey(10m), CreateKey(20m) };

        _ = new Order(customerId, keys);

        Assert.All(keys, key => Assert.Equal(customerId, key.OwnerId));
    }

    [Fact]
    public void Constructor_WithSoldKey_Throws()
    {
        var key = CreateKey(10m);
        key.SellTo(Guid.NewGuid());

        Assert.Throws<DomainException>(() => new Order(Guid.NewGuid(), new List<Key> { key }));
    }

    [Fact]
    public void Constructor_WithInactiveKey_Throws()
    {
        var key = CreateKey(10m);
        key.Deactivate();

        Assert.Throws<DomainException>(() => new Order(Guid.NewGuid(), new List<Key> { key }));
    }

    [Fact]
    public void Constructor_WithDuplicateKeys_Throws()
    {
        var key = CreateKey(10m);

        Assert.Throws<DomainException>(() => new Order(Guid.NewGuid(), new List<Key> { key, key }));
    }

    [Fact]
    public void Constructor_WithNoKeys_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => new Order(Guid.NewGuid(), new List<Key>()));
    }

    [Fact]
    public void Constructor_WithEmptyCustomerId_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => new Order(Guid.Empty, new List<Key> { CreateKey(10m) }));
    }
}