using Microsoft.EntityFrameworkCore;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Domain.Entities;
using SmtOrders.Infrastructure.DataAccess;

namespace SmtOrders.Infrastructure.Repositories;

public class OrderRepository(AppDbContext appDbContext) : Repository<Order>(appDbContext), IOrderRepository
{
    public async Task<Order?> GetOrderByIdWithBoardsAndComponentsAsync(int id, CancellationToken token = default)
    {
        return await AppDbSets.Include(o => o.Boards)
                              .ThenInclude(b => b.Components)
                              .AsSplitQuery()
                              .AsNoTracking()
                              .FirstOrDefaultAsync(o => o.Id == id, token);
    }
}
