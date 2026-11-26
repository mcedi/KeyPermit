using System.Net;
using System.Net.Http.Json;

namespace KeyPermit.Api.IntegrationTests;

public class OrdersTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public OrdersTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateOrder_WithoutToken_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/orders", new { keyIds = new[] { Guid.NewGuid() } });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_AsCustomer_Returns201()
    {
        var keyId = await CreateKeyAsync();
        var customer = await AuthHelper.CreateCustomerClientAsync(_factory);

        var response = await customer.PostAsJsonAsync("/api/orders", new { keyIds = new[] { keyId } });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_KeyAlreadySold_Returns409()
    {
        var keyId = await CreateKeyAsync();
        var firstCustomer = await AuthHelper.CreateCustomerClientAsync(_factory);
        var secondCustomer = await AuthHelper.CreateCustomerClientAsync(_factory);
        await firstCustomer.PostAsJsonAsync("/api/orders", new { keyIds = new[] { keyId } });

        var response = await secondCustomer.PostAsJsonAsync("/api/orders", new { keyIds = new[] { keyId } });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task GetOrderById_OtherCustomersOrder_Returns404()
    {
        var keyId = await CreateKeyAsync();
        var owner = await AuthHelper.CreateCustomerClientAsync(_factory);
        var attacker = await AuthHelper.CreateCustomerClientAsync(_factory);
        var created = await owner.PostAsJsonAsync("/api/orders", new { keyIds = new[] { keyId } });
        var orderId = await created.Content.ReadFromJsonAsync<Guid>();

        var response = await attacker.GetAsync($"/api/orders/{orderId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateKey_AsCustomer_Returns403()
    {
        var customer = await AuthHelper.CreateCustomerClientAsync(_factory);

        var response = await customer.PostAsJsonAsync("/api/keys", new { name = "Hack" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email = CustomWebApplicationFactory.AdminEmail, password = "Wrong123!" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // Admin creates category, type, publisher and a key; returns the key id
    private async Task<Guid> CreateKeyAsync()
    {
        var admin = await AuthHelper.CreateAdminClientAsync(_factory);
        var unique = Guid.NewGuid().ToString("N")[..8];

        var categoryId = await PostAndReadIdAsync(admin, "/api/key-categories", new { name = $"Category {unique}" });
        var typeId = await PostAndReadIdAsync(admin, "/api/key-types", new { name = $"Type {unique}" });
        var publisherId = await PostAndReadIdAsync(admin, "/api/key-publishers", new { name = $"Publisher {unique}" });

        return await PostAndReadIdAsync(admin, "/api/keys", new
        {
            name = $"Key {unique}",
            price = 19.99m,
            activationCode = $"CODE-{unique}",
            keyCategoryId = categoryId,
            keyTypeId = typeId,
            keyPublisherId = publisherId
        });
    }

    private static async Task<Guid> PostAndReadIdAsync(HttpClient client, string url, object body)
    {
        var response = await client.PostAsJsonAsync(url, body);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Guid>();
    }
}