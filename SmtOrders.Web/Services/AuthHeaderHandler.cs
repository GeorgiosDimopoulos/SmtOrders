using System.Net;
using System.Net.Http.Headers;

namespace SmtOrders.Web.Services;

/// <summary>Adds "Authorization: Bearer ..." to every API call and logs the user out when the API answers 401.</summary>
public class AuthHeaderHandler(TokenStore tokens) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        await tokens.LoadAsync();
        if (tokens.AccessToken is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        var response = await base.SendAsync(request, ct);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            await tokens.ClearAsync(); // expired or invalid token: the router then shows the login page

        return response;
    }
}
