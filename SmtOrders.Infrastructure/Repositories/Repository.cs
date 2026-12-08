using Microsoft.EntityFrameworkCore;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Domain.Entities;
using SmtOrders.Infrastructure.DataAccess;

namespace SmtOrders.Infrastructure.Repositories;

public class Repository<T>(AppDbContext appDbContext) : IRepository<T> where T : BaseEntity
{
    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken token = default)
    {
        return await appDbContext.Set<T>().AsNoTracking().ToListAsync(token);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken token = default)
    {
        return await appDbContext.Set<T>().FindAsync(new object[] { id }, token);
    }

    public async Task AddAsync(T entity, CancellationToken token = default)
    {
        await appDbContext.Set<T>().AddAsync(entity, token);
    }

    public void Delete(T entity)
    {
        appDbContext.Set<T>().Remove(entity);
    }

    public void Update(T entity)
    {
        appDbContext.Set<T>().Update(entity);
    }
}