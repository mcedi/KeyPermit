using KeyPermit.Domain.Entities;
using KeyPermit.Domain.Exceptions;

namespace KeyPermit.Domain.Tests;

public class KeyTests
{
    private static Key CreateKey(string name = "Windows 11 Pro", decimal price = 49.99m) =>
        new(name, null, null, price, "CODE-1234", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

    [Fact]
    public void Constructor_WithValidData_TrimsNameAndIsActive()
    {
        var key = CreateKey(name: "  Windows 11 Pro  ");

        Assert.Equal("Windows 11 Pro", key.Name);
        Assert.True(key.IsActive);
        Assert.False(key.IsSold);
    }

    [Fact]
    public void Constructor_WithEmptyName_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateKey(name: " "));
    }

    [Fact]
    public void Constructor_WithZeroPrice_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateKey(price: 0));
    }

    [Fact]
    public void SellTo_SetsOwnerAndUpdatedAt()
    {
        var key = CreateKey();
        var customerId = Guid.NewGuid();

        key.SellTo(customerId);

        Assert.Equal(customerId, key.OwnerId);
        Assert.True(key.IsSold);
        Assert.NotNull(key.UpdatedAt);
    }

    [Fact]
    public void SellTo_WhenAlreadySold_Throws()
    {
        var key = CreateKey();
        key.SellTo(Guid.NewGuid());

        Assert.Throws<DomainException>(() => key.SellTo(Guid.NewGuid()));
    }

    [Fact]
    public void SellTo_WhenInactive_Throws()
    {
        var key = CreateKey();
        key.Deactivate();

        Assert.Throws<DomainException>(() => key.SellTo(Guid.NewGuid()));
    }
}