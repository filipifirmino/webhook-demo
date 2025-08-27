using Microsoft.AspNetCore.Mvc;
using WebHookDemo.Application.Services;
using WebHookDemo.Domain.Entities;

namespace WebHookDemo.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class SubscriptionsController(SubscriptionService service) : ControllerBase
{
    private readonly SubscriptionService _service = service;

    [HttpPost]
    public async Task<IActionResult> CreateSubscription([FromBody] Subscription subscription)
    {
        var sub = await _service.CreateAsync(subscription.CallbackUrl, subscription.EventTypes);
        return CreatedAtAction(null, new { id = subscription.Id },
            new { subscription.Id, subscription.CallbackUrl, sub.EventTypes, sub.Secret });
    }
    public record CreateSubscriptionRequest(string CallbackUrl, string[] EventTypes);
    
}