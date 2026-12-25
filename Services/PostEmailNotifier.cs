using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text.RegularExpressions;
using PindahWebsite3.Models;

namespace PindahWebsite3.Services;

/// <summary>
/// Emails the owner when a post goes live, with the link, the cover image and ready-to-paste text for X
/// (which is posted by hand). Sent through SMTP (ZeptoMail).
/// Config: Smtp:Host, Smtp:Port, Smtp:User, Smtp:Password, Smtp:From, Smtp:FromName, Notify:To.
/// </summary>
public class PostEmailNotifier
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<PostEmailNotifier> _logger;

    public PostEmailNotifier(IConfiguration configuration, ILogger<PostEmailNotifier> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_configuration["Smtp:Host"]) &&
        !string.IsNullOrWhiteSpace(_configuration["Smtp:Password"]) &&
        !string.IsNullOrWhiteSpace(_configuration["Notify:To"]);

    public async Task<bool> SendPostLiveAsync(News article, bool sentToSocial, CancellationToken ct = default)
    {
        if (!IsConfigured)
        {
            return false;
        }

        var baseUrl = (_configuration["Site:BaseUrl"] ?? "https://pindah.org").TrimEnd('/');
        var link = $"{baseUrl}/news/details/{article.Slug}";
        var cover = $"{baseUrl}/news/cover/{article.Slug}.jpg";
        var plain = Regex.Replace(article.Content ?? string.Empty, "<[^>]*>", " ");
        plain = Regex.Replace(plain, @"\s+", " ").Trim();
        var summary = plain.Length > 220 ? plain[..217] + "..." : plain;
        var social = string.IsNullOrWhiteSpace(article.SocialText) ? summary : article.SocialText.Trim();
        var xText = $"{(social.Length > 220 ? social[..217] + "..." : social)}\n\n{link}";
        var socialLine = sentToSocial
            ? "Sent to the social automation (Facebook and LinkedIn)."
            : "The social automation was NOT notified (no webhook configured, or it failed). Check the CMS calendar.";

        var html = $@"<div style=""font-family:Segoe UI,Arial,sans-serif;max-width:600px;color:#243042"">
<h2 style=""font-family:Georgia,serif;color:#0d1b2a;margin:0 0 8px"">{WebUtility.HtmlEncode(article.Heading)}</h2>
<p style=""margin:0 0 16px""><a href=""{link}"">{link}</a></p>
<img src=""{cover}"" alt="""" style=""width:100%;border-radius:8px;margin-bottom:16px"" />
<p>{socialLine}</p>
<h3 style=""margin:24px 0 6px"">Paste into X</h3>
<pre style=""white-space:pre-wrap;background:#f7f5f0;border:1px solid #e4e0d6;border-radius:8px;padding:12px;font-family:inherit"">{WebUtility.HtmlEncode(xText)}</pre>
<p style=""font-size:13px;color:#647184"">Cover for X: <a href=""{cover}"">{cover}</a></p>
</div>";

        var text = $"{article.Heading}\n{link}\n\n{socialLine}\n\nPaste into X:\n{xText}\n\nCover: {cover}";

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(_configuration["Smtp:From"] ?? "mail@mailing.pindah.org", _configuration["Smtp:FromName"] ?? "Pindah"),
                Subject = $"Posted: {article.Heading}",
                Body = text
            };
            message.To.Add(_configuration["Notify:To"]!);
            message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(html, null, MediaTypeNames.Text.Html));

            using var client = new SmtpClient(_configuration["Smtp:Host"], int.TryParse(_configuration["Smtp:Port"], out var port) ? port : 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_configuration["Smtp:User"], _configuration["Smtp:Password"])
            };
            await client.SendMailAsync(message, ct);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Post confirmation email failed for {Slug}", article.Slug);
            return false;
        }
    }
}
