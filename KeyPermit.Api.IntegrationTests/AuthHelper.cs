using System.Net.Http.Headers;
using System.Net.Http.Json;
using KeyPermit.Application.Auth;

namespace KeyPermit.Api.IntegrationTests;

public static class AuthHelper
{
    public static async Task<HttpClient> CreateCustomerClientAsync(CustomWebApplicationFactory factory)
    {
        var client = factory.CreateClient();
        var email = $"customer-{Guid.NewGuid()}@test.local";
        const string password = "Customer123!";

        var register = await client.PostAsJsonAsync("/api/auth/register", new { email, password });
        register.EnsureSuccessStatusCode();

        await LoginAsync(client, email, password);
        return client;
    }

    public static async Task<HttpClient> CreateAdminClientAsync(CustomWebApplicationFactory factory)
    {
        var client = factory.CreateClient();
        await LoginAsync(client, CustomWebApplicationFactory.AdminEmail, CustomWebApplicationFactory.AdminPassword);
        return client;
    }

    private static async Task LoginAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }
}