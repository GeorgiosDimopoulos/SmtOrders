using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Interfaces.IRepositories;

public interface IBoardRepository : IRepository<Board>
{
    public Task<IReadOnlyList<Board>> GetAllBoardsWithComponentsAsync(CancellationToken token = default);
    public Task<Board?> GetBoardWithComponentsAsync(int id, CancellationToken token = default);
}