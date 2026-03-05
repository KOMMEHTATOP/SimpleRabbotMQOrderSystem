using Microsoft.AspNetCore.Mvc;
using Order.API.Services;

namespace Order.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IRabbitMQProducer _rabbitMQProducer;

        public OrderController(IRabbitMQProducer rabbitMQProducer)
        {
            _rabbitMQProducer = rabbitMQProducer;
        }

        [HttpPost]
        public async Task<IActionResult> AddOrder(string order)
        {
            await _rabbitMQProducer.PublishAsync(order);
            return Ok();
        }
    }
}
