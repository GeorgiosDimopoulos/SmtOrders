using Microsoft.AspNetCore.Mvc;
using SmtOrders.Application.DTOs;
using SmtOrders.Application.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SmtOrders.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(OrderService orderService) : ControllerBase
    {
        // GET: api/<OrdersController>
        [HttpGet]
        public async Task<IEnumerable<OrderDto>> Get(CancellationToken cancellationToken)
        {
            return await orderService.GetAllAsync(cancellationToken);
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<OrderDto> Get(int id, CancellationToken cancellationToken)
        {
            return await orderService.GetByIdAsync(id, cancellationToken) ?? throw new Exception($"Order with id {id} not found");
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task Post([FromBody] string value)
        {
            var orderDto = new CreateOrderDto
            {
                Description = value,
                OrderDate = DateTime.UtcNow
            };

            await orderService.CreateAsync(orderDto, CancellationToken.None);
        }

        // PUT api/<OrdersController>/5
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] string value)
        {
            var orderDto = new UpdateOrderDto
            {
                Description = value,
                OrderDate = DateTime.UtcNow
            };

            await orderService.UpdateAsync(id, orderDto, CancellationToken.None);
        }

        // DELETE api/<OrdersController>/5
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await orderService.DeleteAsync(id, CancellationToken.None);
        }
    }
}
