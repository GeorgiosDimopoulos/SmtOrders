using Microsoft.EntityFrameworkCore;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Domain.Entities;
using SmtOrders.Infrastructure.DataAccess;

namespace SmtOrders.Infrastructure.Repositories;

public class OrderRepository(AppDbContext appDbContext) : Repository<Order>(appDbContext), IOrderRepository
{
    public async Task<Order?> GetOrderWithBoardsAndComponentsAsync(int id, CancellationToken token = default)
    {
        return await appDbContext.Set<Order>()
                                 .Include(o => o.Boards)
                                 .ThenInclude(b => b.Components)
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(o => o.Id == id, token);
    }
}