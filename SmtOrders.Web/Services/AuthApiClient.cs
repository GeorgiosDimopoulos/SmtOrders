using System.Net.Http.Json;

namespace SmtOrders.Web.Services;

/// <summary>Calls the API's Identity endpoints (/api/auth/...).</summary>
public class AuthApiClient(HttpClient http, TokenStore tokens)
{
    private sealed record LoginRequest(string Email, string Password);
    private sealed record LoginResponse(string AccessToken, string RefreshToken, int ExpiresIn);

    /// <summary>Returns false when the email or password is wrong.</summary>
    public async Task<bool> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/auth/login", new LoginRequest(email, password), ct);
        if (!response.IsSuccessStatusCode)
            return false;

        var login = await response.Content.ReadFromJsonAsync<LoginResponse>(ct);
        if (login is null)
            return false;

        await tokens.SaveAsync(login.AccessToken, email);
        return true;
    }

    public Task LogoutAsync() => tokens.ClearAsync();
}
