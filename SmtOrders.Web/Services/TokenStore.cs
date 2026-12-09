using Microsoft.JSInterop;

namespace SmtOrders.Web.Services;

/// <summary>
/// Keeps the access token in memory and in localStorage (so a page refresh stays logged in).
/// Registered as a singleton because HttpClient handlers run in their own DI scope.
/// </summary>
public class TokenStore(IJSRuntime js)
{
    private const string TokenKey = "smtorders.token";
    private const string EmailKey = "smtorders.email";
    private bool _loaded;

    public string? AccessToken { get; private set; }
    public string? Email { get; private set; }

    /// <summary>Raised on login and logout so the UI can update.</summary>
    public event Action? Changed;

    public async Task LoadAsync()
    {
        if (_loaded) return;
        AccessToken = await js.InvokeAsync<string?>("localStorage.getItem", TokenKey);
        Email = await js.InvokeAsync<string?>("localStorage.getItem", EmailKey);
        _loaded = true;
    }

    public async Task SaveAsync(string accessToken, string email)
    {
        (AccessToken, Email, _loaded) = (accessToken, email, true);
        await js.InvokeVoidAsync("localStorage.setItem", TokenKey, accessToken);
        await js.InvokeVoidAsync("localStorage.setItem", EmailKey, email);
        Changed?.Invoke();
    }

    public async Task ClearAsync()
    {
        (AccessToken, Email, _loaded) = (null, null, true);
        await js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        await js.InvokeVoidAsync("localStorage.removeItem", EmailKey);
        Changed?.Invoke();
    }
}
