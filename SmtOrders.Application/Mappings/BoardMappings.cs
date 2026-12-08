using SmtOrders.Application.DTOs;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Mappings;

public static class BoardMappings
{
    public static BoardDto ToDto(this Board board) => new(
        Id: board.Id,
        Description: board.Description,
        Length: board.Length,
        Width: board.Width,
        OrderId: board.OrderId,
        CreatedAt: board.CreatedAt,
        UpdatedAt: board.UpdatedAt,
        Components: board.Components.Select(c => c.ToDto()).ToList());

    public static Board ToEntity(this CreateBoardDto dto)
    {
        return new Board
        {
            Description = dto.Description,
            Length = dto.Length,
            Width = dto.Width,
            OrderId = dto.OrderId
        };
    }

    public static void UpdateEntity(this Board board, UpdateBoardDto dto)
    {
        board.Description = dto.Description;
        board.Length = dto.Length;
        board.Width = dto.Width;
    }
}
