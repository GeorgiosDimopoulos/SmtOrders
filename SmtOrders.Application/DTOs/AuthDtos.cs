using System.ComponentModel.DataAnnotations;

namespace SmtOrders.Application.DTOs;

public record LoginDto
{
    [Required, StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Password { get; set; } = string.Empty;
}

public record TokenDto(string Token, DateTime ExpiresAt);
