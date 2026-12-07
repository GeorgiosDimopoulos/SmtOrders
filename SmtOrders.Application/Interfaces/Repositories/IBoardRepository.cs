using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Interfaces.IRepositories;

public interface IBoardRepository : IRepository<Board>
{
    public Task<IReadOnlyList<Board>> GetAllWithComponentsAsync(CancellationToken token = default);
}