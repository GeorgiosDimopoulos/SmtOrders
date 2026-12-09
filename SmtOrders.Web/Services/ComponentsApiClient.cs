using System.Net.Http.Json;
using SmtOrders.Application.DTOs;

namespace SmtOrders.Web.Services;

public class ComponentsApiClient(HttpClient http)
{
    private const string Route = "api/Components";

    public async Task<IReadOnlyList<ComponentDto>> GetAllAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<ComponentDto>>(Route, ct) ?? [];

    public async Task<ComponentDto?> CreateAsync(CreateComponentDto dto, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync(Route, dto, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ComponentDto>(ct);
    }

    public async Task UpdateAsync(int id, UpdateComponentDto dto, CancellationToken ct = default)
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
