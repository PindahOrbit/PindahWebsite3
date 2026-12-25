using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using PindahWebsite3.Areas.Identity.Data;
using PindahWebsite3.Data;
using PindahWebsite3.Models;
using PindahWebsite3.Services;
using Quartz;

namespace PindahWebsite3.Jobs;

/// <summary>
/// Publishes queued posts when their scheduled time arrives, then tells the social automation to post them.
/// Runs every two minutes, so the site publishes on its own whether or not anyone is logged in.
/// Each step is isolated: a failure sending to social media or building images can never stop a post
/// publishing, stop other posts, or stop the confirmation email. Posts that were published but never reached
/// the social automation are retried automatically for a day.
/// </summary>
[DisallowConcurrentExecution]
public class ScheduledPublishJob : IJob
{
    private const int MaxCatchUpAttempts = 8;
    private static readonly TimeSpan CatchUpDelay = TimeSpan.FromMinutes(6);
    private static readonly TimeSpan CatchUpWindow = TimeSpan.FromHours(24);

    // In-memory attempt counter so a permanently failing webhook is not hammered every two minutes.
    private static readonly ConcurrentDictionary<int, int> CatchUpAttempts = new();

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ScheduledPublishJob> _logger;

    public ScheduledPublishJob(IServiceScopeFactory scopeFactory, ILogger<ScheduledPublishJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PindahWebsite3Context>();
        var notifier = scope.ServiceProvider.GetRequiredService<SocialNotifier>();
        var emailer = scope.ServiceProvider.GetRequiredService<PostEmailNotifier>();
        var ct = context.CancellationToken;
        var now = DateTime.UtcNow;

        var due = await db.News
            .Where(n => n.Status == NewsStatus.Draft && n.ScheduledAt != null && n.ScheduledAt <= now)
            .OrderBy(n => n.ScheduledAt)
            .ToListAsync(ct);

        foreach (var article in due)
        {
            try
            {
                article.Status = NewsStatus.Published;
                article.DatePublished = now;
                article.DateModified = now;
                article.ScheduledAt = null;
                await db.SaveChangesAsync(ct);
                _logger.LogInformation("Published scheduled post {Slug}", article.Slug);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Publishing scheduled post {Slug} failed", article.Slug);
                continue;
            }

            var sentToSocial = await TrySendSocialAsync(db, notifier, article, ct);
            await TryInstagramAsync(notifier, article, ct);
            await TryEmailAsync(emailer, article, sentToSocial, ct);
        }

        await CatchUpAsync(db, notifier, now, ct);
    }

    /// <summary>Re-sends posts that were published in the last day but never reached the social automation.</summary>
    private async Task CatchUpAsync(PindahWebsite3Context db, SocialNotifier notifier, DateTime now, CancellationToken ct)
    {
        if (!notifier.IsConfigured)
        {
            return;
        }

        try
        {
            var windowStart = now - CatchUpWindow;
            var settled = now - CatchUpDelay;
            var missed = await db.News
                .Where(n => n.Status == NewsStatus.Published && n.SocialPostedAt == null
                            && n.DatePublished != null && n.DatePublished >= windowStart && n.DatePublished <= settled)
                .OrderBy(n => n.DatePublished)
                .ToListAsync(ct);

            foreach (var article in missed)
            {
                var attempts = CatchUpAttempts.AddOrUpdate(article.Id, 1, (_, n) => n + 1);
                if (attempts > MaxCatchUpAttempts)
                {
                    continue;
                }

                _logger.LogWarning("Catch-up: {Slug} was published but never sent to social media (attempt {Attempt})", article.Slug, attempts);
                await TrySendSocialAsync(db, notifier, article, ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Social catch-up failed");
        }
    }

    private async Task<bool> TrySendSocialAsync(PindahWebsite3Context db, SocialNotifier notifier, News article, CancellationToken ct)
    {
        try
        {
            if (notifier.IsConfigured && article.SocialPostedAt == null && await notifier.NotifyAsync(article, ct))
            {
                article.SocialPostedAt = DateTime.UtcNow;
                await db.SaveChangesAsync(ct);
                return true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Social webhook failed for {Slug}", article.Slug);
        }

        return false;
    }

    private async Task TryInstagramAsync(SocialNotifier notifier, News article, CancellationToken ct)
    {
        try
        {
            // Instagram gets its own swipeable carousel (cover, four key points, call to action).
            if (notifier.InstagramConfigured)
            {
                await notifier.NotifyInstagramArticleAsync(article, ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Instagram webhook failed for {Slug}", article.Slug);
        }
    }

    private async Task TryEmailAsync(PostEmailNotifier emailer, News article, bool sentToSocial, CancellationToken ct)
    {
        try
        {
            await emailer.SendPostLiveAsync(article, sentToSocial, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Post email failed for {Slug}", article.Slug);
        }
    }
}
