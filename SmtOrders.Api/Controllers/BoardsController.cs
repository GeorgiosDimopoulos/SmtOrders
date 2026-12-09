using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces.IServices;

namespace SmtOrders.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BoardsController(IBoardService boardService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BoardDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await boardService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BoardDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var board = await boardService.GetByIdAsync(id, cancellationToken);
        return board is null ? NotFound() : Ok(board);
    }

    [HttpPost]
    public async Task<ActionResult<BoardDto>> Create([FromBody] CreateBoardDto dto, CancellationToken cancellationToken)
    {
        var created = await boardService.CreateAsync(dto, cancellationToken);
        if (created is null)
        {
            return BadRequest($"Order with ID {dto.OrderId} was not found.");
        }

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBoardDto dto, CancellationToken cancellationToken)
    {
        var updated = await boardService.UpdateAsync(id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await boardService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
