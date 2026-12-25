using System.Net.Http.Json;
using System.Text.RegularExpressions;
using PindahWebsite3.Models;

namespace PindahWebsite3.Services;

/// <summary>
/// Tells the automation tool (Make) that a post just went live, with ready-made text and images for each network.
/// Config: Social:WebhookUrl (secret), Site:BaseUrl (default https://pindah.org).
/// </summary>
public class SocialNotifier
{
    private readonly HttpClient _http;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SocialNotifier> _logger;

    public SocialNotifier(HttpClient http, IConfiguration configuration, ILogger<SocialNotifier> logger)
    {
        _http = http;
        _configuration = configuration;
        _logger = logger;
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_configuration["Social:WebhookUrl"]);

    internal static (string Image, string Text) Variant(News article, List<SlideSpec> slides, string v, string baseUrl, string hook, string link, int salt)
    {
        var h = Math.Abs(article.Slug.Aggregate(salt, (acc, ch) => acc * 131 + ch));
        string Slide(int n) => $"{baseUrl}/social/article/{article.Slug}/{n}.jpg?v={v}";
        var point = slides[1 + h / 4 % 4];

        // LinkedIn (salt 23) is shifted two places so it never uses the same format as Facebook on the same day.
        return ((h + (salt == 23 ? 2 : 0)) % 4) switch
        {
            0 => ($"{baseUrl}/news/cover/{article.Slug}.jpg", $"{hook}\n\n{link}"),
            1 => (Slide(1), $"{hook}\n\nRead the full guide: {link}"),
            2 => (Slide(point.Number), $"Key point: {point.Title}\n{point.Body}\n\nFull article: {link}"),
            _ => (Slide(point.Number), $"{article.Heading}\n\n{hook}\n\n{link}")
        };
    }

    /// <summary>Instagram carousels go to their own Make scenario. Config: Social:InstagramWebhookUrl (secret).</summary>
    public bool InstagramConfigured => !string.IsNullOrWhiteSpace(_configuration["Social:InstagramWebhookUrl"]);

    private string BaseUrl => (_configuration["Site:BaseUrl"] ?? "https://pindah.org").TrimEnd('/');

    public Task<bool> NotifyInstagramArticleAsync(News article, CancellationToken ct = default)
    {
        var v = SocialSlideBuilder.Fingerprint(SocialSlideBuilder.ForArticle(article));
        return PostCarouselAsync("article", article.Slug, SocialSlideBuilder.ArticleCaption(article),
            Enumerable.Range(1, SocialSlideBuilder.SlideCount).Select(i => $"{BaseUrl}/social/article/{article.Slug}/{i}.jpg?v={v}").ToList(), ct);
    }

    public Task<bool> NotifyInstagramSpotlightAsync(CustomerStory customer, CancellationToken ct = default)
    {
        var v = SocialSlideBuilder.Fingerprint(SocialSlideBuilder.ForSpotlight(customer, null), customer.LogoUrl);
        return PostCarouselAsync("spotlight", customer.Slug, SocialSlideBuilder.SpotlightCaption(customer),
            Enumerable.Range(1, SocialSlideBuilder.SlideCount).Select(i => $"{BaseUrl}/social/spotlight/{customer.Slug}/{i}.jpg?v={v}").ToList(), ct);
    }

    private async Task<bool> PostCarouselAsync(string type, string slug, string caption, List<string> slideUrls, CancellationToken ct)
    {
        var url = _configuration["Social:InstagramWebhookUrl"];
        if (string.IsNullOrWhiteSpace(url))
        {
            return false;
        }

        // Fixed slide fields (slide1..slide6) map straight onto the Instagram carousel module in Make.
        var payload = new Dictionary<string, object>
        {
            ["type"] = type,
            ["slug"] = slug,
            ["caption"] = caption
        };
        for (var i = 0; i < slideUrls.Count; i++)
        {
            payload[$"slide{i + 1}"] = slideUrls[i];
        }

        try
        {
            using var response = await _http.PostAsJsonAsync(url, payload, ct);
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Sent Instagram {Type} carousel for {Slug}", type, slug);
                return true;
            }

            _logger.LogWarning("Instagram webhook returned {Status} for {Slug}", (int)response.StatusCode, slug);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Instagram webhook failed for {Slug}", slug);
        }

        return false;
    }

    public async Task<bool> NotifyAsync(News article, CancellationToken ct = default)
    {
        var url = _configuration["Social:WebhookUrl"];
        if (string.IsNullOrWhiteSpace(url))
        {
            return false;
        }

        var baseUrl = (_configuration["Site:BaseUrl"] ?? "https://pindah.org").TrimEnd('/');
        var link = $"{baseUrl}/news/details/{article.Slug}";
        var plain = Regex.Replace(article.Content ?? string.Empty, "<[^>]*>", " ");
        plain = Regex.Replace(plain, @"\s+", " ").Trim();
        var summary = plain.Length > 220 ? plain[..217] + "..." : plain;
        var text = string.IsNullOrWhiteSpace(article.SocialText) ? summary : article.SocialText.Trim();

        // Facebook and LinkedIn each get a different look every day: the wide cover, the carousel cover,
        // or one of the key-point slides (illustration or real photo), with matching text.
        // If the image variants cannot be built for any reason, fall back to the plain cover and text so the post still goes out.
        string fbImage, fbText, liImage, liText;
        try
        {
            var slides = SocialSlideBuilder.ForArticle(article);
            var v = SocialSlideBuilder.Fingerprint(slides);
            (fbImage, fbText) = Variant(article, slides, v, baseUrl, text, link, 11);
            (liImage, liText) = Variant(article, slides, v, baseUrl, text, link, 23);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Social image variants failed for {Slug}; using the plain cover", article.Slug);
            fbImage = liImage = $"{baseUrl}/news/cover/{article.Slug}.jpg";
            fbText = liText = $"{text}\n\n{link}";
        }

        var payload = new
        {
            title = article.Heading,
            slug = article.Slug,
            url = link,
            summary,
            publishedAtUtc = article.DatePublished ?? DateTime.UtcNow,
            imageUrl = fbImage,
            linkedinImageUrl = liImage,
            squareImageUrl = $"{baseUrl}/news/cover/{article.Slug}.jpg?size=square",
            facebookText = fbText,
            linkedinText = liText,
            instagramCaption = $"{text}\n\nRead more: link in bio (pindah.org/news)",
            xText = $"{(text.Length > 220 ? text[..217] + "..." : text)}\n\n{link}"
        };

        try
        {
            using var response = await _http.PostAsJsonAsync(url, payload, ct);
            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            _logger.LogWarning("Social webhook returned {Status} for {Slug}", (int)response.StatusCode, article.Slug);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Social webhook failed for {Slug}", article.Slug);
        }

        return false;
    }
}
