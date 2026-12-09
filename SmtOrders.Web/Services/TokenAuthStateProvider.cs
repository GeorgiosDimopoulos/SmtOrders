using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace SmtOrders.Web.Services;

/// <summary>Tells Blazor who is logged in, based on the token in <see cref="TokenStore"/>.</summary>
public class TokenAuthStateProvider : AuthenticationStateProvider
{
    private readonly TokenStore _tokens;

    public TokenAuthStateProvider(TokenStore tokens)
    {
        _tokens = tokens;
        _tokens.Changed += () => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        await _tokens.LoadAsync();
        if (_tokens.AccessToken is null)
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, _tokens.Email ?? "")], authenticationType: "Bearer");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }
}
