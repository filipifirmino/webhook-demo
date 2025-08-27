using System.Text.Json;
using WebHookDemo.Domain.Entities;
using WebHookDemo.Domain.Interfaces;

namespace WebHookDemo.Application.Services;

public class EventPublisherService(ISubscriptionRepository subs, IOutboxRepository outbox)
{
    public async Task PublishDomainEventAsync(string eventType, object payload)
    {
        var payloadJson = JsonSerializer.Serialize(payload);
        var subs1 = await subs.GetActiveByEventTypeAsync(eventType);

        foreach (var s in subs1)
        {
            var outbox1 = new OutboxMessage(s.Id, Guid.NewGuid().ToString(), eventType, payloadJson);
            await outbox.AddAsync(outbox1);
        }
    } 
}