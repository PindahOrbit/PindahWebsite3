using Microsoft.EntityFrameworkCore;
using PindahWebsite3.Data;
using PindahWebsite3.Services;
using Quartz;

namespace PindahWebsite3.Jobs;

/// <summary>
/// The second Instagram post of the day (17:00 Harare): a customer spotlight carousel, rotating through the
/// published customers that have a story. Recorded in pindah."DataMigrations" so a restart never double-posts.
/// </summary>
[DisallowConcurrentExecution]
public class CustomerSpotlightJob : IJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<CustomerSpotlightJob> _logger;

    public CustomerSpotlightJob(IServiceScopeFactory scopeFactory, ILogger<CustomerSpotlightJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PindahWebsite3Context>();
        var notifier = scope.ServiceProvider.GetRequiredService<SocialNotifier>();
        var ct = context.CancellationToken;

        if (!notifier.InstagramConfigured)
        {
            return;
        }

        var customers = await db.CustomerStories.AsNoTracking()
            .Where(c => c.IsPublished && c.Story != "")
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Id)
            .ToListAsync(ct);
        if (customers.Count == 0)
        {
            return;
        }

        var today = DateTime.UtcNow.Date;
        var marker = $"spotlight-{today:yyyyMMdd}";
        var claimed = await db.Database.ExecuteSqlAsync(
            $"INSERT INTO pindah.\"DataMigrations\" (\"Id\") VALUES ({marker}) ON CONFLICT DO NOTHING", ct);
        if (claimed == 0)
        {
            return; // already posted today
        }

        var customer = customers[(int)((today - new DateTime(2026, 1, 1)).TotalDays % customers.Count)];
        if (!await notifier.NotifyInstagramSpotlightAsync(customer, ct))
        {
            _logger.LogWarning("Customer spotlight for {Slug} was not accepted by the Instagram webhook", customer.Slug);
        }
    }
}
