using Microsoft.EntityFrameworkCore;
using WebHookDemo.Domain.Entities;
using WebHookDemo.Domain.Enums;
using WebHookDemo.Domain.Interfaces;
using WebHookDemo.Infrastructure.Context;

namespace WebHookDemo.Infrastructure.Respositores;

public class OutboxRepository : IOutboxRepository
{
    private readonly AppDbContext _context;
    public OutboxRepository(AppDbContext context) => _context = context;
   
    public async Task AddAsync(OutboxMessage outboxMessage)
    {
        _context.OutboxMessages.Add(outboxMessage);
        await _context.SaveChangesAsync();
    }

    public Task<IEnumerable<OutboxMessage>> GetPendingAsync(int maxItems)
    {
        var now = DateTime.UtcNow;
        return _context.OutboxMessages
            .Where(o => (o.Status == OutboxStatus.Pending || o.Status == OutboxStatus.Retrying)
                        && o.NextAttemptUtc <= now)
            .OrderBy(o => o.NextAttemptUtc)
            .Take(maxItems)
            .ToListAsync()
            .ContinueWith(t => (IEnumerable<OutboxMessage>)t.Result);
    }

    public async Task UpdateAsync(OutboxMessage outboxMessage)
    {
        _context.OutboxMessages.Update(outboxMessage);
        await _context.SaveChangesAsync();
    }
}