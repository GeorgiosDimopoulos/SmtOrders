using Microsoft.Extensions.Logging;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Application.Interfaces.IServices;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Services;

public class AuthService(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    ITokenGenerator tokenGenerator,
    IUnitOfWork unitOfWork,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<TokenDto?> LoginAsync(LoginDto dto, CancellationToken token = default)
    {
        var user = await users.GetByUsernameAsync(dto.Username, token);

        // Same message for "unknown user" and "wrong password" so the log (and the API) do not reveal which one failed
        if (user is null || !passwordHasher.Verify(user.PasswordHash, dto.Password))
        {
            logger.LogWarning("Failed login attempt for username {Username}.", dto.Username);
            return null;
        }

        logger.LogInformation("User {Username} (ID {UserId}) logged in.", user.Username, user.Id);
        return tokenGenerator.Generate(user);
    }

    public async Task EnsureUserAsync(string username, string password, CancellationToken token = default)
    {
        if (await users.GetByUsernameAsync(username, token) is not null)
            return;

        var user = new User { Username = username, PasswordHash = passwordHasher.Hash(password) };
        await users.AddAsync(user, token);
        await unitOfWork.SaveChangesAsync(token);

        logger.LogInformation("User {Username} has been created.", username);
    }
}
