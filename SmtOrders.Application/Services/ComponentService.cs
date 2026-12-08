using Microsoft.Extensions.Logging;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces;
using SmtOrders.Application.Interfaces.IRepositories;
using SmtOrders.Application.Interfaces.IServices;
using SmtOrders.Application.Mappings;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Services;

public class ComponentService(
    IRepository<Component> componentsRepository,
    IRepository<Board> boardsRepository,
    IUnitOfWork unitOfWork,
    ILogger<ComponentService> logger) : IComponentService
{
    public async Task<IReadOnlyList<ComponentDto>> GetAllAsync(CancellationToken token = default)
    {
        var components = await componentsRepository.GetAllAsync(token);
        return components.Select(c => c.ToDto()).ToList();
    }

    public async Task<ComponentDto?> GetByIdAsync(int id, CancellationToken token = default)
    {
        var component = await componentsRepository.GetByIdAsync(id, token);
        if (component == null)
        {
            logger.LogWarning("Component with ID {ComponentId} was not found.", id);
            return null;
        }

        return component.ToDto();
    }

    public async Task<ComponentDto?> CreateAsync(CreateComponentDto dto, CancellationToken token = default)
    {
        var board = await boardsRepository.GetByIdAsync(dto.BoardId, token);
        if (board == null)
        {
            logger.LogWarning("Cannot create component: board with ID {BoardId} was not found.", dto.BoardId);
            return null;
        }

        var componentEntity = dto.ToEntity();
        await componentsRepository.AddAsync(componentEntity, token);
        await unitOfWork.SaveChangesAsync(token);

        logger.LogInformation("Component with ID {ComponentId} has been created for board {BoardId}.", componentEntity.Id, componentEntity.BoardId);
        return componentEntity.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken token = default)
    {
        var component = await componentsRepository.GetByIdAsync(id, token);
        if (component == null)
        {
            logger.LogWarning("Attempted to delete component with ID {ComponentId}, but it was not found.", id);
            return false;
        }

        componentsRepository.Delete(component);
        await unitOfWork.SaveChangesAsync(token);

        logger.LogInformation("Component with ID {ComponentId} has been deleted.", id);
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateComponentDto dto, CancellationToken token = default)
    {
        var component = await componentsRepository.GetByIdAsync(id, token);
        if (component == null)
        {
            logger.LogWarning("Attempted to update component with ID {ComponentId}, but it was not found.", id);
            return false;
        }

        component.UpdateEntity(dto);
        componentsRepository.Update(component);
        await unitOfWork.SaveChangesAsync(token);

        logger.LogInformation("Component with ID {ComponentId} has been updated.", id);
        return true;
    }
}
