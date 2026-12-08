using SmtOrders.Application.DTOs;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Mappings;

public static class OrderMappings
{
    public static OrderDto ToDto(this Order order) => new(
        Id: order.Id,
        Description: order.Description,
        CreatedAt: order.CreatedAt,
        UpdatedAt: order.UpdatedAt,
        OrderDate: order.OrderDate,
        Boards: order.Boards.Select(b => b.ToDto()).ToList());

    public static Order ToEntity(this CreateOrderDto dto)
    {
        return new Order
        {
            Description = dto.Description,
            OrderDate = dto.OrderDate!.Value
        };
    }

    public static void UpdateEntity(this Order order, UpdateOrderDto dto)
    {
        order.Description = dto.Description;
        order.OrderDate = dto.OrderDate;
    }
}
