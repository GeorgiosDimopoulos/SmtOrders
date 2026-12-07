using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Interfaces.IRepositories;

public interface IOrderRepository : IRepository<Order>
{
    public Task<IReadOnlyList<Order>> GetOrderWithBoardsAsync(int id, CancellationToken token = default);
}