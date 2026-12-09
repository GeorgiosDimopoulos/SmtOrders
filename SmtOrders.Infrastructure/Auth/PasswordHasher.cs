using Microsoft.AspNetCore.Identity;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Infrastructure.Auth;

/// <summary>Wraps ASP.NET Core Identity's PBKDF2 hasher (salted, versioned) behind the Application interface.</summary>
public class PasswordHasher : Application.Interfaces.IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(null!, password);

    public bool Verify(string passwordHash, string password) =>
        _hasher.VerifyHashedPassword(null!, passwordHash, password) != PasswordVerificationResult.Failed;
}
