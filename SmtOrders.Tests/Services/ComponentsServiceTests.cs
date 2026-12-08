using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Application.Services;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Tests.Services;

public class ComponentsServiceTests
{
    private readonly Mock<IRepository<Component>> _componentRepository = new();
    private readonly Mock<IRepository<Board>> _boardRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly ComponentService _componentService;

    public ComponentsServiceTests()
    {
        var componentRepositoryObject = _componentRepository.Object;
        var boardRepositoryObject = _boardRepository.Object;
        var unitOfWorkObject = _unitOfWork.Object;
        _componentService = new ComponentService(componentRepositoryObject, boardRepositoryObject, unitOfWorkObject, NullLogger<ComponentService>.Instance);
    }

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_ComponentsExist_ReturnsAllComponents()
    {
        // Arrange
        _componentRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new() { Id = 1, Description = "Component 1", Quantity = 10, BoardId = 1 },
                new() { Id = 2, Description = "Component 2", Quantity = 5, BoardId = 1 }
            ]);

        // Act
        var result = await _componentService.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_NoComponents_ReturnsEmptyList()
    {
        // Arrange
        _componentRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        // Act
        var result = await _componentService.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    #endregion

    #region GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_ComponentExists_ReturnsMappedDto()
    {
        // Arrange
        var component = new Component { Id = 30, Description = "Resistor 10k", Quantity = 100, BoardId = 2 };
        _componentRepository.Setup(r => r.GetByIdAsync(30, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(component);

        // Act
        var result = await _componentService.GetByIdAsync(30);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(component.Id, result.Id);
        Assert.Equal(component.Description, result.Description);
        Assert.Equal(component.Quantity, result.Quantity);
        Assert.Equal(component.BoardId, result.BoardId);
    }

    [Fact]
    public async Task GetByIdAsync_ComponentMissing_ReturnsNull()
    {
        // Arrange
        _componentRepository.Setup(r => r.GetByIdAsync(30, It.IsAny<CancellationToken>()))
                            .ReturnsAsync((Component?)null);

        // Act
        var result = await _componentService.GetByIdAsync(30);

        // Assert
        Assert.Null(result);
    }

    #endregion

    #region CreateAsync

    [Fact]
    public async Task CreateAsync_BoardExists_AddsComponentAndSavesOnce()
    {
        // Arrange
        _boardRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new Board { Id = 1, Description = "Board 1" });
        var componentDto = new CreateComponentDto { Description = "New Component", Quantity = 10, BoardId = 1 };

        // Act
        await _componentService.CreateAsync(componentDto);

        // Assert
        _componentRepository.Verify(r => r.AddAsync(It.Is<Component>(c => c.Description == "New Component" && c.BoardId == 1), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_BoardExists_ReturnsMappedDto()
    {
        // Arrange
        _boardRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new Board { Id = 1, Description = "Board 1" });
        var componentDto = new CreateComponentDto { Description = "New Component", Quantity = 10, BoardId = 1 };

        // Act
        var result = await _componentService.CreateAsync(componentDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(componentDto.Description, result.Description);
        Assert.Equal(componentDto.Quantity, result.Quantity);
        Assert.Equal(componentDto.BoardId, result.BoardId);
    }

    [Fact]
    public async Task CreateAsync_BoardMissing_ReturnsNullAndDoesNotSave()
    {
        // Arrange
        _boardRepository.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
                        .ReturnsAsync((Board?)null);
        var componentDto = new CreateComponentDto { Description = "New Component", Quantity = 10, BoardId = 99 };

        // Act
        var result = await _componentService.CreateAsync(componentDto);

        // Assert
        Assert.Null(result);
        _componentRepository.Verify(r => r.AddAsync(It.IsAny<Component>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region UpdateAsync

    [Fact]
    public async Task UpdateAsync_ComponentExists_UpdatesFieldsAndSaves()
    {
        // Arrange
        var component = new Component { Id = 3, Description = "Old", Quantity = 10, BoardId = 1 };
        _componentRepository.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(component);
        var componentDto = new UpdateComponentDto { Description = "New", Quantity = 25 };

        // Act
        var result = await _componentService.UpdateAsync(3, componentDto);

        // Assert
        Assert.True(result);
        Assert.Equal("New", component.Description);
        Assert.Equal(25, component.Quantity);
        Assert.Equal(1, component.BoardId);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ComponentMissing_ReturnsFalseAndDoesNotSave()
    {
        // Arrange
        _componentRepository.Setup(r => r.GetByIdAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync((Component?)null);
        var componentDto = new UpdateComponentDto { Description = "New", Quantity = 25 };

        // Act
        var result = await _componentService.UpdateAsync(4, componentDto);

        // Assert
        Assert.False(result);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region DeleteAsync

    [Fact]
    public async Task DeleteAsync_ComponentExists_DeletesSavesAndReturnsTrue()
    {
        // Arrange
        var component = new Component { Id = 5, Description = "Old", Quantity = 10, BoardId = 1 };
        _componentRepository.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(component);

        // Act
        var result = await _componentService.DeleteAsync(5);

        // Assert
        Assert.True(result);
        _componentRepository.Verify(r => r.Delete(component), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ComponentMissing_ReturnsFalseAndDoesNotSave()
    {
        // Arrange
        _componentRepository.Setup(r => r.GetByIdAsync(6, It.IsAny<CancellationToken>())).ReturnsAsync((Component?)null);

        // Act
        var result = await _componentService.DeleteAsync(6);

        // Assert
        Assert.False(result);
        _componentRepository.Verify(r => r.Delete(It.IsAny<Component>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion
}
