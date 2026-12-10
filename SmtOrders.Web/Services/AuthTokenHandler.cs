using System.Net;
using System.Net.Http.Headers;

namespace SmtOrders.Web.Services;

/// <summary>Adds the bearer token to every API call and signs the user out when the API answers 401 (expired or invalid token).</summary>
public class AuthTokenHandler(JwtAuthenticationStateProvider authProvider) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await authProvider.GetTokenAsync();
        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized && token is not null)
            await authProvider.SignOutAsync();

        return response;
    }
}
