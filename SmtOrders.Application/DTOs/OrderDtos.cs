using System.ComponentModel.DataAnnotations;

namespace SmtOrders.Application.DTOs;

public record OrderDto(
    int Id,
    string Description,
    DateTime OrderDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<BoardDto> Boards);

public record CreateOrderDto
{
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime? OrderDate { get; set; }
}

public record UpdateOrderDto
{
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime OrderDate { get; set; }
}
