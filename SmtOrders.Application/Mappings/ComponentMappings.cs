using SmtOrders.Application.DTOs;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Mappings;

public static class ComponentMappings
{
    public static ComponentDto ToDto(this Component component) => new(
        Id : component.Id,
        Description : component.Description,
        Quantity : component.Quantity,
        BoardId : component.BoardId,
        CreatedAt : component.CreatedAt,
        UpdatedAt : component.UpdatedAt);

    public static Component ToEntity(this CreateComponentDto dto) => new()
    {
        Description = dto.Description,
        Quantity = dto.Quantity,
        BoardId = dto.BoardId        
    };

    public static void UpdateEntity(this Component component, UpdateComponentDto dto)
    {
        component.Description = dto.Description;
        component.Quantity = dto.Quantity;
    }
}