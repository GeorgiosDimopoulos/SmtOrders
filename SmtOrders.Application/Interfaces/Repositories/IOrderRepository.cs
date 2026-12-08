using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Interfaces.IRepositories;

public interface IOrderRepository : IRepository<Order>
{
    public Task<Order?> GetOrderWithBoardsAndComponentsAsync(int id, CancellationToken token = default);
}