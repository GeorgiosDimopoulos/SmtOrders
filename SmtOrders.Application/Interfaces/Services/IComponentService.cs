using SmtOrders.Application.DTOs;

namespace SmtOrders.Application.Interfaces.IServices;

public interface IComponentService
{
    Task<IReadOnlyList<ComponentDto>> GetAllAsync(CancellationToken token = default);
    Task<ComponentDto?> GetByIdAsync(int id, CancellationToken token = default);
    Task<ComponentDto?> CreateAsync(CreateComponentDto dto, CancellationToken token = default);
    Task<bool> UpdateAsync(int id, UpdateComponentDto dto, CancellationToken token = default);
    Task<bool> DeleteAsync(int id, CancellationToken token = default);
}
