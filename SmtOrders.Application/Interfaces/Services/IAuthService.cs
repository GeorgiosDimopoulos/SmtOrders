using SmtOrders.Application.DTOs;

namespace SmtOrders.Application.Interfaces.IServices;

public interface IAuthService
{
    /// <summary>Returns a token when the credentials match the configured admin login, otherwise null.</summary>
    TokenDto? Login(LoginDto dto);
}
