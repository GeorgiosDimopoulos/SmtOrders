using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Application.Services;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<ITokenGenerator> _tokens = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _service = new AuthService(_users.Object, _hasher.Object, _tokens.Object, _unitOfWork.Object, NullLogger<AuthService>.Instance);
    }

    #region LoginAsync

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        var user = new User { Id = 1, Username = "admin", PasswordHash = "hash" };
        var expected = new TokenDto("jwt", DateTime.UtcNow.AddHours(1));
        _users.Setup(r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("hash", "secret")).Returns(true);
        _tokens.Setup(t => t.Generate(user)).Returns(expected);

        var result = await _service.LoginAsync(new LoginDto { Username = "admin", Password = "secret" });

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ReturnsNull()
    {
        _users.Setup(r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>()))
              .ReturnsAsync(new User { Id = 1, Username = "admin", PasswordHash = "hash" });
        _hasher.Setup(h => h.Verify("hash", "wrong")).Returns(false);

        var result = await _service.LoginAsync(new LoginDto { Username = "admin", Password = "wrong" });

        Assert.Null(result);
        _tokens.Verify(t => t.Generate(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_UnknownUser_ReturnsNull()
    {
        _users.Setup(r => r.GetByUsernameAsync("ghost", It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var result = await _service.LoginAsync(new LoginDto { Username = "ghost", Password = "x" });

        Assert.Null(result);
        _tokens.Verify(t => t.Generate(It.IsAny<User>()), Times.Never);
    }

    #endregion

    #region EnsureUserAsync

    [Fact]
    public async Task EnsureUserAsync_UserMissing_CreatesUserWithHashedPassword()
    {
        _users.Setup(r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);
        _hasher.Setup(h => h.Hash("secret")).Returns("hashed");

        await _service.EnsureUserAsync("admin", "secret");

        _users.Verify(r => r.AddAsync(It.Is<User>(u => u.Username == "admin" && u.PasswordHash == "hashed"), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EnsureUserAsync_UserExists_DoesNothing()
    {
        _users.Setup(r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>()))
              .ReturnsAsync(new User { Id = 1, Username = "admin" });

        await _service.EnsureUserAsync("admin", "secret");

        _users.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion
}
