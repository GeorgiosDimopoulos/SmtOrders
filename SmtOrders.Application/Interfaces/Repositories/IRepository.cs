using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Interfaces.IRepositories;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id, CancellationToken token = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken token = default);
    Task AddAsync(T entity, CancellationToken token = default);
    void Update(T entity);
    void Delete(T entity);
}
