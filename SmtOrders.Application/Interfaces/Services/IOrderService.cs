using SmtOrders.Application.DTOs;

namespace SmtOrders.Application.Interfaces.IServices;

public interface IOrderService
{
    Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken token = default);
    Task<OrderDto?> GetByIdAsync(int id, CancellationToken token = default);
    Task<OrderDto> CreateAsync(CreateOrderDto dto, CancellationToken token = default);
    Task<bool> UpdateAsync(int id, UpdateOrderDto dto, CancellationToken token = default);
    Task<bool> DeleteAsync(int id, CancellationToken token = default);
}
