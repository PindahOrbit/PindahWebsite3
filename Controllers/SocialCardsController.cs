using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PindahWebsite3.Data;
using PindahWebsite3.Services;

namespace PindahWebsite3.Controllers;

/// <summary>Public carousel slide images that Instagram downloads when a post is published.</summary>
public class SocialCardsController : Controller
{
    private readonly PindahWebsite3Context _context;
    private readonly IWebHostEnvironment _env;

    public SocialCardsController(PindahWebsite3Context context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpGet("/social/article/{slug}/{n:int}.jpg")]
    [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Article(string slug, int n)
    {
        var article = await _context.News.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Slug == slug && a.Status == Models.NewsStatus.Published);
        return article == null ? NotFound() : Slide(SocialSlideBuilder.ForArticle(article), n);
    }

    [HttpGet("/social/spotlight/{slug}/{n:int}.jpg")]
    [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Spotlight(string slug, int n)
    {
        var customer = await _context.CustomerStories.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Slug == slug && c.IsPublished);
        return customer == null ? NotFound() : Slide(SocialSlideBuilder.ForSpotlight(customer, LogoFile(customer.LogoUrl)), n);
    }

    private IActionResult Slide(List<SlideSpec> slides, int n) =>
        n < 1 || n > slides.Count ? NotFound() : File(SocialCardRenderer.Render(slides[n - 1]), "image/jpeg");

    /// <summary>Maps a logo URL on this site to its file on disk so the renderer can draw it.</summary>
    internal string? LogoFile(string? logoUrl)
    {
        if (string.IsNullOrWhiteSpace(logoUrl)) return null;

        var path = logoUrl.StartsWith("https://pindah.org/", StringComparison.OrdinalIgnoreCase)
            ? logoUrl["https://pindah.org".Length..]
            : logoUrl.StartsWith('/') ? logoUrl : null;
        if (path == null) return null;

        var full = Path.GetFullPath(Path.Combine(_env.WebRootPath, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));
        return full.StartsWith(Path.GetFullPath(_env.WebRootPath), StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(full) ? full : null;
    }
}
