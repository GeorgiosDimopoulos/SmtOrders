using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Application.Services;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Tests.Services;

public class OrdersServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly OrderService _orderService;

    public OrdersServiceTests()
    {
        var orderRepositoryObject = _orderRepository.Object;
        var unitOfWorkObject = _unitOfWork.Object;
        _orderService = new OrderService(orderRepositoryObject, unitOfWorkObject, NullLogger<OrderService>.Instance);
    }

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_OrdersExist_ReturnsAllOrders()
    {
        // Arrange
        _orderRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                        .ReturnsAsync(
                        [
                            new() { Id = 1, Description = "Order 1" },
                            new() { Id = 2, Description = "Order 2" }
                        ]);

        // Act
        var result = await _orderService.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_NoOrders_ReturnsEmptyList()
    {
        // Arrange
        _orderRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                        .ReturnsAsync([]);

        // Act
        var result = await _orderService.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    #endregion

    #region GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_OrderExists_ReturnsMappedDto()
    {
        // Arrange
        var order = new Order { Id = 10, Description = "TestOrder1", OrderDate = DateTime.UtcNow };
        _orderRepository.Setup(r => r.GetOrderByIdWithBoardsAndComponentsAsync(10, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(order);

        // Act
        var result = await _orderService.GetByIdAsync(10);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(order.Id, result.Id);
        Assert.Equal(order.Description, result.Description);
        Assert.Equal(order.OrderDate, result.OrderDate);
    }

    [Fact]
    public async Task GetByIdAsync_OrderMissing_ReturnsNull()
    {
        // Arrange
        _orderRepository.Setup(r => r.GetOrderByIdWithBoardsAndComponentsAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync((Order?)null);

        // Act
        var result = await _orderService.GetByIdAsync(11);

        // Assert
        Assert.Null(result);
    }

    #endregion

    #region CreateAsync

    [Fact]
    public async Task CreateAsync_ValidDto_AddsOrderAndSavesOnce()
    {
        // Arrange
        var orderDto = new CreateOrderDto { Description = "New Order", OrderDate = DateTime.UtcNow };

        // Act
        var result = await _orderService.CreateAsync(orderDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Order", result.Description);
        Assert.Equal(orderDto.OrderDate, result.OrderDate);
        _orderRepository.Verify(r => r.AddAsync(It.Is<Order>(o => o.Description == "New Order"), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region UpdateAsync

    [Fact]
    public async Task UpdateAsync_OrderExists_UpdatesFieldsAndSaves()
    {
        // Arrange
        var order = new Order { Id = 3, Description = "Old", OrderDate = new DateTime(2026, 1, 1) };
        _orderRepository.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        var orderDto = new UpdateOrderDto { Description = "New", OrderDate = new DateTime(2026, 12, 1) };

        // Act
        var result = await _orderService.UpdateAsync(3, orderDto);

        // Assert
        Assert.True(result);
        Assert.Equal("New", order.Description);
        Assert.Equal(orderDto.OrderDate, order.OrderDate);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_OrderMissing_ReturnsFalseAndDoesNotSave()
    {
        // Arrange
        _orderRepository.Setup(r => r.GetByIdAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync((Order?)null);
        var orderDto = new UpdateOrderDto { Description = "New", OrderDate = new DateTime(2026, 12, 1) };

        // Act
        var result = await _orderService.UpdateAsync(4, orderDto);

        // Assert
        Assert.False(result);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region DeleteAsync

    [Fact]
    public async Task DeleteAsync_OrderExists_DeletesSavesAndReturnsTrue()
    {
        // Arrange
        var order = new Order { Id = 5, Description = "Old", OrderDate = new DateTime(2026, 1, 1) };
        _orderRepository.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(order);

        // Act
        var result = await _orderService.DeleteAsync(5);

        // Assert
        Assert.True(result);
        _orderRepository.Verify(r => r.Delete(order), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_OrderMissing_ReturnsFalseAndDoesNotSave()
    {
        // Arrange
        _orderRepository.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync((Order?)null);

        // Act
        var result = await _orderService.DeleteAsync(5);

        // Assert
        Assert.False(result);
        _orderRepository.Verify(r => r.Delete(It.IsAny<Order>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion
}
