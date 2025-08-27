using Microsoft.AspNetCore.Mvc;
using WebHookDemo.Application.Services;

namespace WebHookDemo.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrdersController(EventPublisherService publisher) : ControllerBase
{
    private readonly EventPublisherService _publisher = publisher;
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest req)
    {
        // Simula criação de pedido no domínio...
        var order = new { OrderId = Guid.NewGuid().ToString(), req.Amount, req.Currency };

        // Publica evento: aqui EventPublisher criará entradas de Outbox
        await _publisher.PublishDomainEventAsync("order.created", order);

        return Accepted(order);
    }

    public record CreateOrderRequest(decimal Amount, string Currency);
}