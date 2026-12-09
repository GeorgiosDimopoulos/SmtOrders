using SmtOrders.Application.DTOs;

namespace SmtOrders.Application.Interfaces.IServices;

public interface IAuthService
{
    /// <summary>Returns a token when the credentials are valid, otherwise null.</summary>
    Task<TokenDto?> LoginAsync(LoginDto dto, CancellationToken token = default);

    /// <summary>Creates the user if the username is not taken yet. Used to seed the first account.</summary>
    Task EnsureUserAsync(string username, string password, CancellationToken token = default);
}
