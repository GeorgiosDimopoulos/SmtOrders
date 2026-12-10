using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces;
using SmtOrders.Application.Interfaces.IServices;
using SmtOrders.Application.Options;

namespace SmtOrders.Application.Services;

/// <summary>Checks the login against the single admin account from config (no users table).</summary>
public class AuthService(
    IOptions<AuthOptions> options,
    ITokenGenerator tokenGenerator,
    ILogger<AuthService> logger) : IAuthService
{
    public TokenDto? Login(LoginDto dto)
    {
        var admin = options.Value;
        var usernameOk = string.Equals(dto.Username, admin.Username, StringComparison.OrdinalIgnoreCase);
        // Constant-time compare so response timing does not leak how much of the password was right
        var passwordOk = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(dto.Password), Encoding.UTF8.GetBytes(admin.Password));

        // Same result for "unknown user" and "wrong password" so neither the log nor the API reveals which one failed
        if (!usernameOk || !passwordOk)
        {
            logger.LogWarning("Failed login attempt for username {Username}.", dto.Username);
            return null;
        }

        logger.LogInformation("User {Username} logged in.", admin.Username);
        return tokenGenerator.Generate(admin.Username);
    }
}
