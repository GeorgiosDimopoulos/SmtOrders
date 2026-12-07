using SmtOrders.Application.DTOs;

namespace SmtOrders.Application.Interfaces.IServices;

public interface IBoardService
{
    Task<IReadOnlyList<BoardDto>> GetAllAsync(CancellationToken token = default);
    Task<BoardDto?> GetByIdAsync(int id, CancellationToken token = default);
    Task<BoardDto?> CreateAsync(CreateBoardDto dto, CancellationToken token = default);
    Task<bool> UpdateAsync(int id, UpdateBoardDto dto, CancellationToken token = default);
    Task<bool> DeleteAsync(int id, CancellationToken token = default);
}
