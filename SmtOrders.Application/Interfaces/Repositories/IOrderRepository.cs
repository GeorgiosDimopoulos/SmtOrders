using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Interfaces.IRepositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetOrderByIdWithBoardsAndComponentsAsync(int id, CancellationToken token = default);
}
