using Microsoft.Extensions.Hosting;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using WebHookDemo.Domain.Interfaces;
using WebHookDemo.Infrastructure.Signing;

namespace WebHookDemo.Worker;

public class DeliveryWorker(IServiceScopeFactory scopeFactory, IHttpClientFactory httpFactory)
    : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly IHttpClientFactory _httpFactory = httpFactory;
    private readonly TimeSpan _allowedSkew = TimeSpan.FromMinutes(5);
    private const int MaxAttempts = 5;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var outboxRepo = scope.ServiceProvider.GetRequiredService<IOutboxRepository>();
            var subRepo = scope.ServiceProvider.GetRequiredService<ISubscriptionRepository>();
            var client = _httpFactory.CreateClient();

            var items = (await outboxRepo.GetPendingAsync(20)).ToList();

            foreach (var item in items)
            {
                var sub = await subRepo.GetByIdAsync(item.SubscriptionId);
                if (sub == null)
                {
                    item.MarkDeadLetter();
                    await outboxRepo.UpdateAsync(item);
                    continue;
                }

                try
                {
                    // Prepara request
                    var ts = DateTimeOffset.UtcNow;
                    var sig = SigningService.ComputeSignature(sub.Secret, ts, item.Payload);

                    using var req = new HttpRequestMessage(HttpMethod.Post, sub.CallbackUrl);
                    req.Content = new StringContent(item.Payload, System.Text.Encoding.UTF8, "application/json");
                    req.Headers.Add("X-Event-Id", item.EventId);
                    req.Headers.Add("X-Event-Type", item.EventType);
                    req.Headers.Add("X-Timestamp", ts.ToString("o"));
                    req.Headers.Add("X-Signature", sig);

                    var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
                    var resp = await client.SendAsync(req, cts.Token);

                    if ((int)resp.StatusCode >= 200 && (int)resp.StatusCode < 300)
                    {
                        item.MarkSucceeded();
                        await outboxRepo.UpdateAsync(item);
                    }
                    else if ((int)resp.StatusCode >= 400 && (int)resp.StatusCode < 500 && resp.StatusCode != System.Net.HttpStatusCode.TooManyRequests)
                    {
                        // client error (bad request, gone ...) -> dead letter
                        item.MarkDeadLetter();
                        await outboxRepo.UpdateAsync(item);
                    }
                    else
                    {
                        // transient (5xx or 429) -> retry
                        var backoff = ComputeBackoff(item.Attempts);
                        item.MarkAttemptFailed(backoff);
                        if (item.Attempts >= MaxAttempts) item.MarkDeadLetter();
                        await outboxRepo.UpdateAsync(item);
                    }
                }
                catch (Exception)
                {
                    var backoff = ComputeBackoff(item.Attempts);
                    item.MarkAttemptFailed(backoff);
                    if (item.Attempts >= MaxAttempts) item.MarkDeadLetter();
                    await outboxRepo.UpdateAsync(item);
                }
            }

            // Wait a bit before next batch
            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }
    private static TimeSpan ComputeBackoff(int attempts)
    {
        // exponential with jitter
        var exp = Math.Pow(2, Math.Max(0, attempts));
        var jitter = Random.Shared.NextDouble() * 0.5;
        var secs = Math.Max(1, exp * (1 + jitter));
        return TimeSpan.FromSeconds(secs);
    }
}