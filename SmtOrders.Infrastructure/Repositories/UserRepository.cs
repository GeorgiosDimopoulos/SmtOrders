using Microsoft.EntityFrameworkCore;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Domain.Entities;
using SmtOrders.Infrastructure.DataAccess;

namespace SmtOrders.Infrastructure.Repositories;

public class UserRepository(AppDbContext context) : Repository<User>(context), IUserRepository
{
    public async Task<User?> GetByUsernameAsync(string username, CancellationToken token = default)
    {
        return await AppDbSets.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username, token);
    }
}
