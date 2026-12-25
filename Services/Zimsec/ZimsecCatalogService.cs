using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace PindahWebsite3.Services.Zimsec;

public class ZimsecCatalogService : IZimsecCatalogService
{
    private readonly IWebHostEnvironment _env;
    private static readonly HashSet<string> ValidLevels = new(StringComparer.OrdinalIgnoreCase) { "o-level", "a-level" };

    private readonly PindahWebsite3.Data.ZimsecContext _db;

    public ZimsecCatalogService(IWebHostEnvironment env, PindahWebsite3.Data.ZimsecContext db)
    {
        _env = env;
        _db = db;
    }

    public string LibraryRoot => Path.Combine(_env.WebRootPath, "zimsec");

    /// <summary>Library tree from the indexed documents, so it is the same on any host (PDFs may not be on disk yet).</summary>
    public IReadOnlyList<ZimsecLevelNode> GetTreeFromDisk()
    {
        var groups = _db.Documents.AsNoTracking()
            .GroupBy(d => new { d.Level, d.SubjectSlug })
            .Select(g => new { g.Key.Level, g.Key.SubjectSlug, Count = g.Count() })
            .ToList();

        return groups
            .Where(g => ValidLevels.Contains(g.Level))
            .GroupBy(g => g.Level.ToLowerInvariant())
            .OrderBy(g => g.Key)
            .Select(g => new ZimsecLevelNode(
                g.Key,
                FormatLevelDisplay(g.Key),
                g.OrderBy(x => x.SubjectSlug)
                    .Select(x => new ZimsecSubjectNode(x.SubjectSlug, FormatSubjectDisplay(x.SubjectSlug), x.Count))
                    .ToList()))
            .ToList();
    }

    public string FormatLevelDisplay(string slug) => slug.ToLowerInvariant() switch
    {
        "o-level" => "O Level",
        "a-level" => "A Level",
        _ => ToTitle(slug)
    };

    public string FormatSubjectDisplay(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return slug;
        return ToTitle(slug.Replace('-', ' '));
    }

    public string? ResolvePhysicalPath(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return null;
        var normalized = relativePath.Replace('\\', '/').TrimStart('/');
        var full = Path.GetFullPath(Path.Combine(LibraryRoot, normalized.Replace('/', Path.DirectorySeparatorChar)));
        var rootFull = Path.GetFullPath(LibraryRoot);
        if (!full.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase)) return null;
        return File.Exists(full) ? full : null;
    }

    private static string ToTitle(string value)
    {
        var ti = CultureInfo.InvariantCulture.TextInfo;
        return ti.ToTitleCase(value.ToLowerInvariant());
    }
}
