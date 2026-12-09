using SmtOrders.Application.DTOs;

namespace SmtOrders.Web.Services;

public interface IOrdersApiClient
{
    Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken ct = default);
    Task<OrderDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OrderDto> CreateAsync(CreateOrderDto dto, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdateOrderDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public class OrdersApiClient(HttpClient http) : ApiClientBase(http), IOrdersApiClient
{
    private const string BaseUri = "api/orders";

    public Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken ct = default) =>
        GetListAsync<OrderDto>(BaseUri, ct);

    public Task<OrderDto?> GetByIdAsync(int id, CancellationToken ct = default) =>
        GetOrDefaultAsync<OrderDto>($"{BaseUri}/{id}", ct);

    public Task<OrderDto> CreateAsync(CreateOrderDto dto, CancellationToken ct = default) =>
        PostAsync<CreateOrderDto, OrderDto>(BaseUri, dto, ct);

    public Task UpdateAsync(int id, UpdateOrderDto dto, CancellationToken ct = default) =>
        PutAsync($"{BaseUri}/{id}", dto, ct);

    public Task DeleteAsync(int id, CancellationToken ct = default) =>
        DeleteAsync($"{BaseUri}/{id}", ct);
}
