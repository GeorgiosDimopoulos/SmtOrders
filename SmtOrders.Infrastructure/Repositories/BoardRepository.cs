using Microsoft.EntityFrameworkCore;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Domain.Entities;
using SmtOrders.Infrastructure.DataAccess;

namespace SmtOrders.Infrastructure.Repositories;

public class BoardRepository(AppDbContext appDbContext) : Repository<Board>(appDbContext), IBoardRepository
{
    public async Task<IReadOnlyList<Board>> GetAllBoardsWithComponentsAsync(CancellationToken token = default)
    {
        return await appDbContext.Set<Board>()
                                 .Include(b => b.Components)
                                 .AsNoTracking()
                                 .ToListAsync(token);       
    }

    public async Task<Board?> GetBoardWithComponentsAsync(int id, CancellationToken token = default)
    {
        return await appDbContext.Set<Board>()
                                 .Include(b => b.Components)
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(b => b.Id == id, token);
    }
}