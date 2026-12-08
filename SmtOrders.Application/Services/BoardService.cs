using Microsoft.Extensions.Logging;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Application.Interfaces.IServices;
using SmtOrders.Application.Mappings;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Services;

public class BoardService(
    IBoardRepository boardsRepository,
    IRepository<Order> ordersRepository,
    IUnitOfWork unitOfWork,
    ILogger<BoardService> logger) : IBoardService
{
    public async Task<IReadOnlyList<BoardDto>> GetAllAsync(CancellationToken token = default)
    {
        var boards = await boardsRepository.GetAllAsync(token);
        return boards.Select(b => b.ToDto()).ToList();
    }

    public async Task<BoardDto?> GetByIdAsync(int id, CancellationToken token = default)
    {
        var board = await boardsRepository.GetBoardWithComponentsAsync(id, token);
        if (board == null)
        {
            logger.LogWarning("Board with ID {BoardId} was not found.", id);
            return null;
        }

        return board.ToDto();
    }

    public async Task<BoardDto?> CreateAsync(CreateBoardDto dto, CancellationToken token = default)
    {
        var order = await ordersRepository.GetByIdAsync(dto.OrderId, token);
        if (order == null)
        {
            logger.LogWarning("Cannot create board: order with ID {OrderId} was not found.", dto.OrderId);
            return null;
        }

        var board = dto.ToEntity();
        await boardsRepository.AddAsync(board, token);
        await unitOfWork.SaveChangesAsync(token);

        logger.LogInformation("Board with ID {BoardId} has been created for order {OrderId}.", board.Id, board.OrderId);
        return board.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken token = default)
    {
        var board = await boardsRepository.GetByIdAsync(id, token);
        if (board == null)
        {
            logger.LogWarning("Attempted to delete board with ID {BoardId}, but it was not found.", id);
            return false;
        }

        boardsRepository.Delete(board);
        await unitOfWork.SaveChangesAsync(token);

        logger.LogInformation("Board with ID {BoardId} has been deleted.", id);
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateBoardDto dto, CancellationToken token = default)
    {
        var board = await boardsRepository.GetByIdAsync(id, token);
        if (board == null)
        {
            logger.LogWarning("Attempted to update board with ID {BoardId}, but it was not found.", id);
            return false;
        }

        board.UpdateEntity(dto);
        boardsRepository.Update(board);
        await unitOfWork.SaveChangesAsync(token);

        logger.LogInformation("Board with ID {BoardId} has been updated.", id);
        return true;
    }
}
