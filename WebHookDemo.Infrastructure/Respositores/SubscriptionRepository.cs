using Microsoft.EntityFrameworkCore;
using WebHookDemo.Domain.Entities;
using WebHookDemo.Domain.Interfaces;
using WebHookDemo.Infrastructure.Context;

namespace WebHookDemo.Infrastructure.Respositores;

public class SubscriptionRepository : ISubscriptionRepository
{
    private readonly AppDbContext _context;
    public SubscriptionRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(Subscription sub)
    {
        _context.Subscriptions.Add(sub);
        await _context.SaveChangesAsync();
    }

    public async Task<Subscription?> GetByIdAsync(Guid id)
    => _context.Subscriptions.FirstOrDefault(s => s.Id == id);

    public async Task<IEnumerable<Subscription>> GetActiveByEventTypeAsync(string eventType)
    => await _context.Subscriptions
        .Where(s => s.Active && EF.Functions.Like(EF.Property<string>(s, "EventTypes"), $"%{eventType}%"))
        .ToListAsync()
        .ContinueWith(IEnumerable<Subscription> (t) => t.Result);
}