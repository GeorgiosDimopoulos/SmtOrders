using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces;
using SmtOrders.Application.Options;
using SmtOrders.Application.Services;

namespace SmtOrders.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<ITokenGenerator> _tokens = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        var options = Microsoft.Extensions.Options.Options.Create(new AuthOptions { Username = "admin", Password = "secret" });
        _service = new AuthService(options, _tokens.Object, NullLogger<AuthService>.Instance);
    }

    [Fact]
    public void Login_ValidCredentials_ReturnsToken()
    {
        var expected = new TokenDto("jwt", DateTime.UtcNow.AddHours(1));
        _tokens.Setup(t => t.Generate("admin")).Returns(expected);

        var result = _service.Login(new LoginDto { Username = "admin", Password = "secret" });

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Login_UsernameInOtherCase_ReturnsToken()
    {
        var expected = new TokenDto("jwt", DateTime.UtcNow.AddHours(1));
        _tokens.Setup(t => t.Generate("admin")).Returns(expected);

        var result = _service.Login(new LoginDto { Username = "Admin", Password = "secret" });

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Login_WrongPassword_ReturnsNull()
    {
        var result = _service.Login(new LoginDto { Username = "admin", Password = "wrong" });

        Assert.Null(result);
        _tokens.Verify(t => t.Generate(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Login_UnknownUser_ReturnsNull()
    {
        var result = _service.Login(new LoginDto { Username = "ghost", Password = "secret" });

        Assert.Null(result);
        _tokens.Verify(t => t.Generate(It.IsAny<string>()), Times.Never);
    }
}
