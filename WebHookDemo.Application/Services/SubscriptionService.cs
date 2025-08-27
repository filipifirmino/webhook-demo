using WebHookDemo.Domain.Entities;
using WebHookDemo.Domain.Interfaces;

namespace WebHookDemo.Application.Services;

public class SubscriptionService(ISubscriptionRepository repo)
{
    public async Task<Subscription> CreateAsync(string callbackUrl, IEnumerable<string> events)
    {
        var secret = Guid.NewGuid().ToString("N"); 
        var sub = new Subscription(Guid.NewGuid(), callbackUrl, events, secret);
        await repo.AddAsync(sub);
        return sub;
    }
}