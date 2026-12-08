using Microsoft.AspNetCore.Mvc;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SmtOrders.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BoardsController(BoardService boardService) : ControllerBase
    {
        // GET: api/<BoardsController>
        [HttpGet]
        public async Task<IEnumerable<BoardDto>> Get(CancellationToken cancellationToken)
        {
            return await boardService.GetAllAsync(cancellationToken);
        }

        // GET api/<BoardsController>/5
        [HttpGet("{id}")]
        public async Task<BoardDto> Get(int id, CancellationToken cancellationToken)
        {
            return await boardService.GetByIdAsync(id, cancellationToken) ?? throw new Exception($"Board with id {id} not found");
        }

        // POST api/<BoardsController>
        [HttpPost]
        public async Task Post([FromBody] int id, [FromBody] string description, [FromBody] int length, [FromBody] int width)
        {
            var boardDto = new CreateBoardDto
            {
                Description = description,
                Length = length,
                OrderId = id,
                Width = width
            };

            await boardService.CreateAsync(boardDto, CancellationToken.None);
        }

        // PUT api/<BoardsController>/5
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] string description, [FromBody] int length, [FromBody] int width)
        {
            var boardDto = new UpdateBoardDto
            {
                Description = description,
                Length = length,
                Width = width
            };

            await boardService.UpdateAsync(id, boardDto, CancellationToken.None);
        }

        // DELETE api/<BoardsController>/5
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await boardService.DeleteAsync(id, CancellationToken.None);
        }
    }
}
