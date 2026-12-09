using System.ComponentModel.DataAnnotations;

namespace SmtOrders.Application.DTOs;

public record BoardDto(
    int Id,
    string Description,
    int Length,
    int Width,
    int OrderId,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<ComponentDto> Components);

public record CreateBoardDto
{
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Must be at least 1.")]
    public int Length { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Must be at least 1.")]
    public int Width { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Must be at least 1.")]
    public int OrderId { get; set; }
}

public record UpdateBoardDto
{
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Must be at least 1.")]
    public int Length { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Must be at least 1.")]
    public int Width { get; set; }
}
