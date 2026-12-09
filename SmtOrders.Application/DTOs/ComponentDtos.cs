using System.ComponentModel.DataAnnotations;

namespace SmtOrders.Application.DTOs;

public record ComponentDto(
    int Id,
    string Description,
    int Quantity,
    int BoardId,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record CreateComponentDto
{
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Must be at least 1.")]
    public int Quantity { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Must be at least 1.")]
    public int BoardId { get; set; }
}

public record UpdateComponentDto
{
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Must be at least 1.")]
    public int Quantity { get; set; }
}
