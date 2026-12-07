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
        
    [Range(1, int.MaxValue)]
    public int Length { get; set; }
    
    [Range(1, int.MaxValue)]
    public int Width { get; set; }

    [Range(1, int.MaxValue)]
    public int OrderId { get; set; }
}    

public record UpdateBoardDto
{
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Length { get; set; }

    [Range(1, int.MaxValue)]
    public int Width { get; set; }
}