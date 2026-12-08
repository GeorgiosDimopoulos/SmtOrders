using Microsoft.AspNetCore.Mvc;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Interfaces.IServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SmtOrders.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComponentsController(IComponentService componentService) : ControllerBase
    {
        // GET: api/<ComponentsController>
        [HttpGet]
        public async Task<IEnumerable<ComponentDto>> Get(CancellationToken cancellationToken)
        {
            return await componentService.GetAllAsync(cancellationToken);
        }

        // GET api/<ComponentsController>/5
        [HttpGet("{id}")]
        public async Task<ComponentDto> Get(int id, CancellationToken cancellationToken)
        {
            return await componentService.GetByIdAsync(id, cancellationToken) ?? throw new Exception($"Component with id {id} not found");
        }

        // POST api/<ComponentsController>
        [HttpPost]
        public async Task Post([FromBody] CreateComponentDto componentDto)
        {
            await componentService.CreateAsync(componentDto, CancellationToken.None);
        }

        // PUT api/<ComponentsController>/5
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] UpdateComponentDto componentDto)
        {
            await componentService.UpdateAsync(id, componentDto, CancellationToken.None);
        }

        // DELETE api/<ComponentsController>/5
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await componentService.DeleteAsync(id, CancellationToken.None);
        }
    }
}
