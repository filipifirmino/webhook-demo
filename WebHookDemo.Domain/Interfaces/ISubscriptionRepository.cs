using WebHookDemo.Domain.Entities;

namespace WebHookDemo.Domain.Interfaces;

public interface ISubscriptionRepository
{
    Task AddAsync(Subscription sub);
    Task<Subscription?> GetByIdAsync(Guid id);
    Task<IEnumerable<Subscription>> GetActiveByEventTypeAsync(string eventType);
}