using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id, CancellationToken token = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken token = default);
    Task AddAsync(T baseEntity, CancellationToken token = default);
    void UpdateAsync(T baseEntity, CancellationToken token = default);
    void DeleteAsync(T baseEntity, CancellationToken token = default);
}