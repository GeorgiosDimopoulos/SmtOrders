using System.Net;
using System.Net.Http.Json;

namespace SmtOrders.Web.Services;

/// <summary>Shared HTTP helpers for the typed API clients.</summary>
public abstract class ApiClientBase(HttpClient http)
{
    protected HttpClient Http { get; } = http;

    /// <summary>GET a single resource; returns null on 404.</summary>
    protected async Task<T?> GetOrDefaultAsync<T>(string uri, CancellationToken ct) where T : class
    {
        using var response = await Http.GetAsync(uri, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<T>(ct);
    }

    protected async Task<IReadOnlyList<T>> GetListAsync<T>(string uri, CancellationToken ct)
    {
        using var response = await Http.GetAsync(uri, ct);
        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<List<T>>(ct) ?? [];
    }

    protected async Task<TResult> PostAsync<TBody, TResult>(string uri, TBody body, CancellationToken ct)
    {
        using var response = await Http.PostAsJsonAsync(uri, body, ct);
        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<TResult>(ct)
               ?? throw new ApiException("The API returned an empty response.");
    }

    protected async Task PutAsync<TBody>(string uri, TBody body, CancellationToken ct)
    {
        using var response = await Http.PutAsJsonAsync(uri, body, ct);
        await EnsureSuccessAsync(response, ct);
    }

    protected async Task DeleteAsync(string uri, CancellationToken ct)
    {
        using var response = await Http.DeleteAsync(uri, ct);
        await EnsureSuccessAsync(response, ct);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(ct);
        var message = response.StatusCode switch
        {
            HttpStatusCode.NotFound => "The item was not found. It may have been deleted.",
            HttpStatusCode.BadRequest when !string.IsNullOrWhiteSpace(body) && !body.TrimStart().StartsWith('{') => body,
            HttpStatusCode.BadRequest => "The API rejected the request. Check the values and try again.",
            _ => $"The API returned {(int)response.StatusCode} ({response.ReasonPhrase})."
        };

        throw new ApiException(message);
    }
}
