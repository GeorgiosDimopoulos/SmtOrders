using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Interfaces.IRepositories;

public interface IBoardRepository : IRepository<Board>
{
    Task<IReadOnlyList<Board>> GetAllBoardsWithComponentsAsync(CancellationToken token = default);
    Task<Board?> GetBoardWithComponentsAsync(int id, CancellationToken token = default);
}
