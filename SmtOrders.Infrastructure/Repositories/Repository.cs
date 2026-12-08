using Microsoft.EntityFrameworkCore;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Domain.Entities;
using SmtOrders.Infrastructure.DataAccess;

namespace SmtOrders.Infrastructure.Repositories;

public class Repository<T>(AppDbContext context) : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext Context = context;
    protected DbSet<T> AppDbSets => Context.Set<T>();

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken token = default)
    {
        return await AppDbSets.AsNoTracking().ToListAsync(token);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken token = default)
    {
        return await AppDbSets.FindAsync(new object[] { id }, token);
    }

    public async Task AddAsync(T entity, CancellationToken token = default)
    {
        await AppDbSets.AddAsync(entity, token);
    }

    public void Delete(T entity)
    {
        AppDbSets.Remove(entity);
    }

    public void Update(T entity)
    {
        AppDbSets.Update(entity);
    }
}