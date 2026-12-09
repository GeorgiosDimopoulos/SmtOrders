using SmtOrders.Application.DTOs;

namespace SmtOrders.Web.Services;

public interface IBoardsApiClient
{
    Task<BoardDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<BoardDto> CreateAsync(CreateBoardDto dto, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdateBoardDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public class BoardsApiClient(HttpClient http) : ApiClientBase(http), IBoardsApiClient
{
    private const string BaseUri = "api/boards";

    public Task<BoardDto?> GetByIdAsync(int id, CancellationToken ct = default) =>
        GetOrDefaultAsync<BoardDto>($"{BaseUri}/{id}", ct);

    public Task<BoardDto> CreateAsync(CreateBoardDto dto, CancellationToken ct = default) =>
        PostAsync<CreateBoardDto, BoardDto>(BaseUri, dto, ct);

    public Task UpdateAsync(int id, UpdateBoardDto dto, CancellationToken ct = default) =>
        PutAsync($"{BaseUri}/{id}", dto, ct);

    public Task DeleteAsync(int id, CancellationToken ct = default) =>
        DeleteAsync($"{BaseUri}/{id}", ct);
}
