using System.Net;
using System.Net.Http.Json;
using SmtOrders.Application.DTOs;

namespace SmtOrders.Web.Services;

public class OrdersApiClient(HttpClient http)
{
    private const string Route = "api/Orders";

    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<OrderDto>>(Route, ct) ?? [];

    /// <summary>Returns the order with its boards, or null if it does not exist.</summary>
    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"{Route}/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<OrderDto>(ct);
    }

    public async Task<OrderDto?> CreateAsync(CreateOrderDto dto, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync(Route, dto, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<OrderDto>(ct);
    }

    public async Task UpdateAsync(int id, UpdateOrderDto dto, CancellationToken ct = default)
    {
        var response = await http.PutAsJsonAsync($"{Route}/{id}", dto, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var response = await http.DeleteAsync($"{Route}/{id}", ct);
        response.EnsureSuccessStatusCode();
    }
}
