using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Application.Services;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Tests.Services;

public class BoardsServiceTests
{
    private readonly Mock<IBoardRepository> _boardRepository = new();
    private readonly Mock<IRepository<Order>> _orderRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly BoardService _boardService;

    public BoardsServiceTests()
    {
        var boardRepositoryObject = _boardRepository.Object;
        var orderRepositoryObject = _orderRepository.Object;
        var unitOfWorkObject = _unitOfWork.Object;
        _boardService = new BoardService(boardRepositoryObject, orderRepositoryObject, unitOfWorkObject, NullLogger<BoardService>.Instance);
    }

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_BoardsExist_ReturnsAllBoards()
    {
        // Arrange
        _boardRepository.Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new() { Id = 1, Description = "Board 1", Length = 100, Width = 200, CreatedAt = DateTime.UtcNow },
                new() { Id = 2, Description = "Board 2", Length = 150, Width = 250, CreatedAt = DateTime.UtcNow }
            ]);

        // Act
        var result = await _boardService.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_NoBoards_ReturnsEmptyList()
    {
        // Arrange
        _boardRepository.Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        // Act
        var result = await _boardService.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    #endregion

    #region GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_BoardExists_ReturnsMappedDtoWithComponents()
    {
        // Arrange
        var board = new Board
        {
            Id = 20,
            Description = "Test Board",
            Length = 100,
            Width = 200,
            OrderId = 1,
            Components =
            [
                new Component { Id = 1, Description = "Component 1", Quantity = 10 },
                new Component { Id = 2, Description = "Component 2", Quantity = 5 }
            ]
        };
        _boardRepository.Setup(repo => repo.GetBoardWithComponentsAsync(20, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(board);

        // Act
        var result = await _boardService.GetByIdAsync(20);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(board.Id, result.Id);
        Assert.Equal(board.Description, result.Description);
        Assert.Equal(board.Length, result.Length);
        Assert.Equal(board.Width, result.Width);
        Assert.Equal(board.OrderId, result.OrderId);
        Assert.Equal(2, result.Components.Count);
        Assert.Equal("Component 1", result.Components[0].Description);
    }

    [Fact]
    public async Task GetByIdAsync_BoardMissing_ReturnsNull()
    {
        // Arrange
        _boardRepository.Setup(repo => repo.GetBoardWithComponentsAsync(20, It.IsAny<CancellationToken>()))
                        .ReturnsAsync((Board?)null);

        // Act
        var result = await _boardService.GetByIdAsync(20);

        // Assert
        Assert.Null(result);
    }

    #endregion

    #region CreateAsync

    [Fact]
    public async Task CreateAsync_OrderExists_AddsBoardAndSavesOnce()
    {
        // Arrange
        _orderRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new Order { Id = 1, Description = "Order 1" });
        var boardDto = new CreateBoardDto { Description = "New Board", Length = 100, Width = 200, OrderId = 1 };

        // Act
        await _boardService.CreateAsync(boardDto);

        // Assert
        _boardRepository.Verify(r => r.AddAsync(It.Is<Board>(b => b.Description == "New Board" && b.OrderId == 1), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_OrderExists_ReturnsMappedDto()
    {
        // Arrange
        _orderRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new Order { Id = 1, Description = "Order 1" });
        var boardDto = new CreateBoardDto { Description = "New Board", Length = 100, Width = 200, OrderId = 1 };

        // Act
        var result = await _boardService.CreateAsync(boardDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(boardDto.Description, result.Description);
        Assert.Equal(boardDto.Length, result.Length);
        Assert.Equal(boardDto.Width, result.Width);
        Assert.Equal(boardDto.OrderId, result.OrderId);
        Assert.Empty(result.Components);
    }

    [Fact]
    public async Task CreateAsync_OrderMissing_ReturnsNullAndDoesNotSave()
    {
        // Arrange
        _orderRepository.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
                        .ReturnsAsync((Order?)null);
        var boardDto = new CreateBoardDto { Description = "New Board", Length = 100, Width = 200, OrderId = 99 };

        // Act
        var result = await _boardService.CreateAsync(boardDto);

        // Assert
        Assert.Null(result);
        _boardRepository.Verify(r => r.AddAsync(It.IsAny<Board>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region UpdateAsync

    [Fact]
    public async Task UpdateAsync_BoardExists_UpdatesFieldsAndSaves()
    {
        // Arrange
        var board = new Board { Id = 3, Description = "Old", Length = 100, Width = 200, OrderId = 1 };
        _boardRepository.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(board);
        var boardDto = new UpdateBoardDto { Description = "New", Length = 150, Width = 250 };

        // Act
        var result = await _boardService.UpdateAsync(3, boardDto);

        // Assert
        Assert.True(result);
        Assert.Equal("New", board.Description);
        Assert.Equal(150, board.Length);
        Assert.Equal(250, board.Width);
        Assert.Equal(1, board.OrderId);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_BoardMissing_ReturnsFalseAndDoesNotSave()
    {
        // Arrange
        _boardRepository.Setup(r => r.GetByIdAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync((Board?)null);
        var boardDto = new UpdateBoardDto { Description = "New", Length = 150, Width = 250 };

        // Act
        var result = await _boardService.UpdateAsync(4, boardDto);

        // Assert
        Assert.False(result);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region DeleteAsync

    [Fact]
    public async Task DeleteAsync_BoardExists_DeletesSavesAndReturnsTrue()
    {
        // Arrange
        var board = new Board { Id = 5, Description = "Old", Length = 100, Width = 200 };
        _boardRepository.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(board);

        // Act
        var result = await _boardService.DeleteAsync(5);

        // Assert
        Assert.True(result);
        _boardRepository.Verify(r => r.Delete(board), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_BoardMissing_ReturnsFalseAndDoesNotSave()
    {
        // Arrange
        _boardRepository.Setup(r => r.GetByIdAsync(6, It.IsAny<CancellationToken>())).ReturnsAsync((Board?)null);

        // Act
        var result = await _boardService.DeleteAsync(6);

        // Assert
        Assert.False(result);
        _boardRepository.Verify(r => r.Delete(It.IsAny<Board>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion
}
