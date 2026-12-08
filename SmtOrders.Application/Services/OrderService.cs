using Microsoft.Extensions.Logging;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Application.Interfaces.IServices;
using SmtOrders.Application.Mappings;

namespace SmtOrders.Application.Services;

public class OrderService(IOrderRepository ordersRepository, IUnitOfWork unitOfWork, ILogger<OrderService> logger) : IOrderService
{
    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken token = default)
    {
        var orders = await ordersRepository.GetAllAsync(token);        
        return orders.Select(o => o.ToDto()).ToList();
    }

    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken token = default)
    {
        var order = await ordersRepository.GetOrderWithBoardsAndComponentsAsync(id, token);
        if (order == null)
        {
            logger.LogWarning("Order with ID {OrderId} was not found.", id);
            return null;
        }

        return order.ToDto();
    }

    public async Task<OrderDto> CreateAsync(CreateOrderDto dto, CancellationToken token = default)
    {
        var orderEntity = dto.ToEntity();
        await ordersRepository.AddAsync(orderEntity, token);
        await unitOfWork.SaveChangesAsync(token);

        logger.LogInformation("Order with ID {OrderId} has been created.", orderEntity.Id);
        return orderEntity.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken token = default)
    {
        var orderEntity = await ordersRepository.GetByIdAsync(id, token);
        if (orderEntity == null)
        {
            logger.LogWarning("Attempted to delete order with ID {OrderId}, but it was not found.", id);
            return false;
        }

        ordersRepository.Delete(orderEntity);
        await unitOfWork.SaveChangesAsync(token);

        logger.LogInformation("Order with ID {OrderId} has been deleted.", id);
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateOrderDto dto, CancellationToken token = default)
    {
        var orderEntity = await ordersRepository.GetByIdAsync(id, token);
        if (orderEntity == null)
        {
            logger.LogWarning("Attempted to update order with ID {OrderId}, but it was not found.", id);
            return false;
        }

        orderEntity.UpdateEntity(dto);
        ordersRepository.Update(orderEntity);
        await unitOfWork.SaveChangesAsync(token);                

        logger.LogInformation("Order with ID {OrderId} has been updated.", id);
        return true;
    }
}
