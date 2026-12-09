using System.Net;
using System.Net.Http.Json;
using SmtOrders.Application.DTOs;

namespace SmtOrders.Web.Services;

public class AuthApiClient(HttpClient http, JwtAuthenticationStateProvider authProvider)
{
    /// <summary>Logs in and stores the token. Returns false when the credentials are wrong.</summary>
    public async Task<bool> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/Auth/login", dto, ct);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return false;

        response.EnsureSuccessStatusCode();
        var token = await response.Content.ReadFromJsonAsync<TokenDto>(ct);
        if (token is null)
            return false;

        await authProvider.SignInAsync(token.Token);
        return true;
    }

    public Task LogoutAsync() => authProvider.SignOutAsync();
}
