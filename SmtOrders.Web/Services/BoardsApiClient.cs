using System.Net.Http.Json;
using SmtOrders.Application.DTOs;

namespace SmtOrders.Web.Services;

public class BoardsApiClient(HttpClient http)
{
    private const string Route = "api/Boards";

    public async Task<IReadOnlyList<BoardDto>> GetAllAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<BoardDto>>(Route, ct) ?? [];

    public async Task<BoardDto?> CreateAsync(CreateBoardDto dto, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync(Route, dto, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BoardDto>(ct);
    }

    public async Task UpdateAsync(int id, UpdateBoardDto dto, CancellationToken ct = default)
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
