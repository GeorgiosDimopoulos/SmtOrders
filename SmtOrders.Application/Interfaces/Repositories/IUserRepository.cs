using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Interfaces.IRepositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken token = default);
}
