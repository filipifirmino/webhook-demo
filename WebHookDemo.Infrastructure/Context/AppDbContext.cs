using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WebHookDemo.Domain.Entities;

namespace WebHookDemo.Infrastructure.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
    {
        
    }
    
    public DbSet<OutboxMessage> OutboxMessages { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Subscription>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(s => s.CallbackUrl).IsRequired();
            b.Property(s => s.Secret).IsRequired();
            b.Property(s => s.Active).IsRequired();
            b.Property(s => s.CreatedAt).IsRequired();
            b.Property(s => s.UpdatedAt).IsRequired();

            b.Property<List<string>>("EventTypes")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, new JsonSerializerOptions()),
                    v => JsonSerializer.Deserialize<List<string>>(v, new JsonSerializerOptions()) ?? new List<string>()
                );
        });
        
        modelBuilder.Entity<OutboxMessage>(b =>
        {
            b.HasKey(o => o.Id);
            b.Property(o => o.SubscriptionId).IsRequired();
            b.Property(o => o.EventId).IsRequired();
            b.Property(o => o.EventType).IsRequired();
            b.Property(o => o.Payload).IsRequired();
            b.Property(o => o.OccurredAtUtc).IsRequired();
            b.Property(o => o.Attempts).IsRequired();
            b.Property(o => o.NextAttemptUtc).IsRequired();
            b.Property(o => o.Status).IsRequired();
        });
    }
}