using WebHookDemo.Domain.Entities;

namespace WebHookDemo.Domain.Interfaces;

public interface IOutboxRepository
{
    Task AddAsync(OutboxMessage outboxMessage);
    Task<IEnumerable<OutboxMessage>> GetPendingAsync(int maxItems);
    Task UpdateAsync(OutboxMessage outboxMessage);
}