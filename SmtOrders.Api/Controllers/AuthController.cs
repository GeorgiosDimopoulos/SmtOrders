using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces.IServices;

namespace SmtOrders.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login([FromBody] LoginDto dto, CancellationToken cancellationToken)
    {
        var token = await authService.LoginAsync(dto, cancellationToken);
        return token is null ? Unauthorized() : Ok(token);
    }
}
