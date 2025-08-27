using WebHookDemo.Domain.Enums;

namespace WebHookDemo.Domain.Entities;

public class OutboxMessage
{
    private OutboxMessage()
    {
    }

    public OutboxMessage(Guid subscriptionId, string eventId, string eventType, string payload)
    {
        Id = Guid.NewGuid();
        SubscriptionId = subscriptionId;
        EventId = eventId;
        EventType = eventType;
        Payload = payload;
        OccurredAtUtc = DateTime.UtcNow;
        Attempts = 0;
        Status = OutboxStatus.Pending;
        NextAttemptUtc = DateTime.UtcNow;
    }
    
    public Guid Id { get; private set; }
    public Guid SubscriptionId { get; private set; }
    public string EventId { get; private set; } = "";
    public string EventType { get; private set; } = "";
    public string Payload { get; private set; } = "";
    public DateTime OccurredAtUtc { get; private set; }
    public int Attempts { get; private set; }
    public DateTime NextAttemptUtc { get; private set; }
    public OutboxStatus Status { get; private set; } = OutboxStatus.Pending;

    public void MarkSucceeded() => Status = OutboxStatus.Succeeded;
    public void MarkDeadLetter() => Status = OutboxStatus.DeadLetter;
    public void MarkAttemptFailed(TimeSpan backoff)
    {
        Attempts++;
        Status = OutboxStatus.Retrying;
        NextAttemptUtc = DateTime.UtcNow.Add(backoff);
    }
   
}