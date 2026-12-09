using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces.IServices;

namespace SmtOrders.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ComponentsController(IComponentService componentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ComponentDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await componentService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ComponentDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var component = await componentService.GetByIdAsync(id, cancellationToken);
        return component is null ? NotFound() : Ok(component);
    }

    [HttpPost]
    public async Task<ActionResult<ComponentDto>> Create([FromBody] CreateComponentDto dto, CancellationToken cancellationToken)
    {
        var created = await componentService.CreateAsync(dto, cancellationToken);
        if (created is null)
        {
            return BadRequest($"Board with ID {dto.BoardId} was not found.");
        }

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateComponentDto dto, CancellationToken cancellationToken)
    {
        var updated = await componentService.UpdateAsync(id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await componentService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
