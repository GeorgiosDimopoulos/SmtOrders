using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace SmtOrders.Web.Services;

/// <summary>
/// Keeps the JWT in the browser's localStorage and exposes it to Blazor as the current user.
/// The token is only read for display/routing here; the API is what actually validates it.
/// </summary>
public class JwtAuthenticationStateProvider(IJSRuntime js) : AuthenticationStateProvider
{
    private const string StorageKey = "authToken";
    private static readonly AuthenticationState Anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await GetTokenAsync();
        return token is null ? Anonymous : new AuthenticationState(CreatePrincipal(token));
    }

    /// <summary>Returns the stored token, or null if there is none or it has expired.</summary>
    public async Task<string?> GetTokenAsync()
    {
        var token = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
        if (string.IsNullOrEmpty(token))
            return null;

        var claims = ParseClaims(token);
        var exp = claims.FirstOrDefault(c => c.Type == "exp")?.Value;
        if (exp is null || DateTimeOffset.FromUnixTimeSeconds(long.Parse(exp)) <= DateTimeOffset.UtcNow)
        {
            await js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
            return null;
        }

        return token;
    }

    public async Task SignInAsync(string token)
    {
        await js.InvokeVoidAsync("localStorage.setItem", StorageKey, token);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task SignOutAsync()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
    }

    private static ClaimsPrincipal CreatePrincipal(string token) =>
        new(new ClaimsIdentity(ParseClaims(token), authenticationType: "jwt", nameType: "unique_name", roleType: "role"));

    private static List<Claim> ParseClaims(string token)
    {
        try
        {
            var payload = token.Split('.')[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            var values = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(Convert.FromBase64String(payload)) ?? [];
            return values.Select(kv => new Claim(kv.Key, kv.Value.ToString())).ToList();
        }
        catch (Exception ex) when (ex is FormatException or JsonException or IndexOutOfRangeException)
        {
            return [];
        }
    }
}
