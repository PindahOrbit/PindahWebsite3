using System.Net;
using System.Text.RegularExpressions;
using PindahWebsite3.Models;

namespace PindahWebsite3.Services;

/// <summary>
/// Turns an article or a customer story into six carousel slides (cover, four points, call to action)
/// using only the text already on the site, so nothing is invented for social media.
/// </summary>
public static class SocialSlideBuilder
{
    public const int SlideCount = 6;

    // Real pictures already on the site (wwwroot/images), grouped by what the slide is about.
    private static readonly Dictionary<string, string[]> Photos = new()
    {
        ["pill"] = new[] { "images/generated/pharmacy-products-generic.png", "images/photos/pharmacy-counter.jpg", "images/photos/doctor-tablet.jpg", "images/photos/nurse-ward.jpg", "images/photos/rural-clinic.jpg", "images/heroes/hero-hospital.jpg" },
        ["stock"] = new[] { "images/photos/warehouse.jpg", "images/heroes/hero-logistics.jpg" },
        ["route"] = new[] { "images/heroes/hero-logistics.jpg", "images/photos/warehouse.jpg" },
        ["book"] = new[] { "images/photos/teacher.jpg", "images/heroes/hero-education.jpg" },
        ["shield"] = new[] { "images/heroes/hero-insurance.jpg", "images/heroes/hero-dms.jpg" },
        ["invoice"] = new[] { "images/heroes/hero-accounting.jpg", "images/photos/team-laptop.jpg" },
        ["growth"] = new[] { "images/heroes/hero-accounting.jpg", "images/heroes/hero-erp.jpg", "images/photos/team-laptop.jpg" },
        ["network"] = new[] { "images/photos/team-laptop.jpg", "images/heroes/hero-erp.jpg" },
        ["dashboard"] = new[] { "images/photos/team-laptop.jpg", "images/heroes/hero-crm.jpg", "images/heroes/hero-erp.jpg" },
    };

    // One picture per ERP module area, so photos can range across the whole platform, not just healthcare.
    private static readonly string[] ModulePhotos =
    {
        "images/heroes/hero-accounting.jpg", "images/heroes/hero-construction.jpg", "images/heroes/hero-crm.jpg",
        "images/heroes/hero-dms.jpg", "images/heroes/hero-education.jpg", "images/heroes/hero-erp.jpg",
        "images/heroes/hero-hospital.jpg", "images/heroes/hero-hr.jpg", "images/heroes/hero-insurance.jpg",
        "images/heroes/hero-logistics.jpg", "images/heroes/hero-manufacturing.jpg", "images/photos/warehouse.jpg",
        "images/photos/team-laptop.jpg", "images/photos/teacher.jpg", "images/generated/pharmacy-products-generic.png",
    };

    /// <summary>
    /// Two photos in three follow the slide's topic; the rest are drawn from every module area
    /// (accounting, construction, CRM, HR, insurance, logistics, manufacturing, education, health...) so the feed stays varied.
    /// </summary>
    private static string PhotoFor(string scene, int salt)
    {
        // Use long and a non-negative remainder: int.MinValue and n / 3 * 7 can overflow, which gave negative indexes.
        var n = Math.Abs((long)salt);
        if (n % 3 == 0)
        {
            return ModulePhotos[(int)((n / 3 * 7 + 3) % ModulePhotos.Length)];
        }

        var pool = Photos.TryGetValue(scene, out var p) ? p : Photos["network"];
        return pool[(int)(n % pool.Length)];
    }

    /// <summary>
    /// Each post gets one of five looks, chosen from its slug so it is stable across the separate image requests:
    /// illustrations only (2 in 5), photo cover, photo cover plus two photo slides, or photo slides under an illustrated cover.
    /// </summary>
    private static int LookFor(string slug) => Math.Abs(slug.Aggregate(17, (h, ch) => h * 131 + ch)) % 5;

    public static List<SlideSpec> ForArticle(News article)
    {
        var points = ExtractPoints(article.Content ?? string.Empty);
        var salt = article.Slug.Aggregate(0, (h, ch) => h * 31 + ch);
        var firstText = Strip(article.Content ?? string.Empty);
        var slides = new List<SlideSpec>
        {
            new(SlideKind.Cover, article.Heading, string.Empty, "Pindah Insights",
                IllustrationPainter.Pick(article.Heading + " " + Shorten(firstText, 300), salt), 1, SlideCount)
        };

        var used = new List<string> { slides[0].Scene };
        for (var i = 0; i < 4; i++)
        {
            var (heading, body) = i < points.Count ? points[i] : ("Why it matters", Shorten(firstText, 200));
            slides.Add(new SlideSpec(SlideKind.Point, heading, body, string.Empty,
                Distinct(heading + " " + body, salt + i + 1, used), i + 2, SlideCount));
        }

        slides.Add(new SlideSpec(SlideKind.Cta, "Read the full guide",
            "Practical, plain-English advice for Zimbabwean businesses, new every day.", string.Empty,
            Distinct(article.Heading, salt + 7, used), SlideCount, SlideCount, null, "pindah.org/news"));
        return ApplyLook(slides, LookFor(article.Slug), salt);
    }

    public static List<SlideSpec> ForSpotlight(CustomerStory c, string? logoPath)
    {
        var paragraphs = (c.Story ?? string.Empty)
            .Replace("\r\n", "\n")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
        var salt = c.Slug.Aggregate(0, (h, ch) => h * 31 + ch);
        var sub = string.Join(" · ", new[] { c.Locations, c.Category }.Where(x => !string.IsNullOrWhiteSpace(x)));
        var basis = c.Name + " " + c.Category + " " + c.ModulesUsed;

        var items = new List<(string Heading, string Body)>();
        if (paragraphs.Count >= 4)
        {
            items.Add(("The challenge", Shorten(paragraphs[0], 240)));
            items.Add(("What it was costing", Shorten(paragraphs[1], 240)));
            items.Add(("What Pindah did", Shorten(paragraphs[2], 250)));
            items.Add(("The outcome", Shorten(paragraphs[^1], 240)));
        }
        else
        {
            if (paragraphs.Count > 0) items.Add(("The challenge", Shorten(paragraphs[0], 240)));
            if (paragraphs.Count > 1) items.Add(("What Pindah did", Shorten(paragraphs[1], 250)));
            if (paragraphs.Count > 2) items.Add(("The outcome", Shorten(paragraphs[2], 240)));
            items.Add(("In short", Shorten(string.IsNullOrWhiteSpace(c.Summary) ? c.Name + " runs on Pindah." : c.Summary, 220)));
        }

        var slides = new List<SlideSpec>
        {
            new(SlideKind.Cover, c.Name, string.Empty, "Customer spotlight",
                IllustrationPainter.Pick(basis, salt), 1, SlideCount, logoPath, sub)
        };

        var used = new List<string> { slides[0].Scene };
        for (var i = 0; i < 4; i++)
        {
            var (heading, body) = i < items.Count ? items[i] : ("Pindah", c.Summary);
            slides.Add(new SlideSpec(SlideKind.Point, heading, body, string.Empty,
                Distinct(heading + " " + body + " " + basis, salt + i + 1, used), i + 2, SlideCount));
        }

        slides.Add(new SlideSpec(SlideKind.Cta, "Run your business on Pindah",
            "Software built in Harare for Zimbabwean businesses, with local onboarding and support.", string.Empty,
            Distinct(basis, salt + 9, used), SlideCount, SlideCount, null, "pindah.org/customers"));
        return slides;
    }

    private static List<SlideSpec> ApplyLook(List<SlideSpec> slides, int look, int salt)
    {
        // look: 0,1 illustrations only | 2 photo cover | 3 photo cover + slides 3 and 5 | 4 photo slides 2-5
        bool Photo(int index) => look switch
        {
            2 => index == 0,
            3 => index is 0 or 2 or 4,
            4 => index is 1 or 2 or 3 or 4,
            _ => false
        };

        for (var i = 0; i < slides.Count - 1; i++)
        {
            if (Photo(i))
            {
                slides[i] = slides[i] with { PhotoPath = PhotoFor(slides[i].Scene, salt + i) };
            }
        }

        return slides;
    }

    /// <summary>The look chosen for a post, for logging and for picking varied Facebook and LinkedIn images.</summary>
    public static int Look(string slug) => LookFor(slug);

    /// <summary>Best scene for the text, but never the same illustration twice in a row within one carousel.</summary>
    private static string Distinct(string text, int salt, List<string> used)
    {
        var scene = IllustrationPainter.Pick(text, salt);
        if (used.Contains(scene))
        {
            var all = IllustrationPainter.Scenes;
            var start = Array.IndexOf(all, scene);
            scene = Enumerable.Range(1, all.Length).Select(k => all[(start + k) % all.Length]).FirstOrDefault(s => !used.Contains(s)) ?? scene;
        }

        used.Add(scene);
        if (used.Count >= IllustrationPainter.Scenes.Length) used.Clear();
        return scene;
    }

    /// <summary>
    /// Short hash of what the slides say. Added to image URLs as ?v= so a CDN (Cloudflare caches .jpg by default)
    /// never serves a stale slide after a story or article is edited.
    /// </summary>
    public static string Fingerprint(IEnumerable<SlideSpec> slides, string extra = "")
    {
        var text = string.Join("|", slides.Select(s => $"{s.Title}~{s.Body}~{s.Scene}~{s.Sub}")) + extra + "|r3";
        var hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text));
        return Convert.ToHexString(hash)[..10].ToLowerInvariant();
    }

    public static string ArticleCaption(News article)
    {
        var hook = string.IsNullOrWhiteSpace(article.SocialText) ? article.Heading : article.SocialText.Trim();
        return $"{hook}\n\nSwipe through the key points →\nFull guide: link in bio (pindah.org/news)\n\n#Pindah #Zimbabwe";
    }

    public static string SpotlightCaption(CustomerStory c)
    {
        var where = string.IsNullOrWhiteSpace(c.Locations) ? string.Empty : $" ({c.Locations})";
        var summary = string.IsNullOrWhiteSpace(c.Summary) ? string.Empty : $"\n\n{c.Summary}";
        var tags = c.Category.Contains("Pharmacy", StringComparison.OrdinalIgnoreCase) || c.IsHealth
            ? "#Pindah #Zimbabwe #Pharmacy" : "#Pindah #Zimbabwe";
        return $"Customer spotlight: {c.Name}{where}.{summary}\n\nSwipe to see what changed →\nMore customer stories: link in bio (pindah.org/customers)\n\n{tags}";
    }

    // ---------- text helpers ----------

    private static List<(string Heading, string Body)> ExtractPoints(string html)
    {
        var points = new List<(string, string)>();
        foreach (Match m in Regex.Matches(html, @"<h2[^>]*>(.*?)</h2>(.*?)(?=<h2|$)", RegexOptions.Singleline | RegexOptions.IgnoreCase))
        {
            var heading = Strip(m.Groups[1].Value);
            if (heading.Length == 0 || Regex.IsMatch(heading, "frequently asked|faq|conclusion|final thoughts|next step", RegexOptions.IgnoreCase))
            {
                continue;
            }

            var p = Regex.Match(m.Groups[2].Value, @"<p[^>]*>(.*?)</p>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            var full = p.Success ? Strip(p.Groups[1].Value) : string.Empty;
            string body;
            if (full.EndsWith(':'))
            {
                // The paragraph introduces a list: carry the first items so the slide is complete.
                var items = Regex.Matches(m.Groups[2].Value, @"<li[^>]*>(.*?)</li>", RegexOptions.Singleline | RegexOptions.IgnoreCase)
                    .Select(x =>
                    {
                        // Use the bold label before the colon ("Accounting: ...") so items are short and never cut mid-word.
                        var t = Strip(x.Groups[1].Value);
                        var colon = t.IndexOf(':');
                        return colon is > 1 and < 60 ? t[..colon] : Shorten(t, 45).TrimEnd('.', '…');
                    })
                    .Where(x => x.Length > 0).Take(3).ToList();
                body = items.Count > 0 ? Shorten(full.TrimEnd(':') + ": " + string.Join("; ", items) + ".", 240) : Shorten(full.TrimEnd(':') + ".", 200);
            }
            else
            {
                body = Shorten(full, 200);
            }

            if (body.Length == 0)
            {
                continue;
            }

            points.Add((heading, body));
            if (points.Count == 4)
            {
                break;
            }
        }

        if (points.Count < 4)
        {
            // Posts without enough sections: use the opening paragraphs as numbered key points.
            foreach (Match p in Regex.Matches(html, @"<p[^>]*>(.*?)</p>", RegexOptions.Singleline | RegexOptions.IgnoreCase))
            {
                var body = Shorten(Strip(p.Groups[1].Value), 200);
                if (body.Length > 40 && points.All(x => x.Item2 != body))
                {
                    points.Add(($"Key point {points.Count + 1}", body));
                }

                if (points.Count == 4)
                {
                    break;
                }
            }
        }

        return points;
    }

    internal static string Strip(string html)
    {
        var text = Regex.Replace(html, "<[^>]*>", " ");
        text = WebUtility.HtmlDecode(text);
        return Regex.Replace(text, @"\s+", " ").Trim();
    }

    /// <summary>Whole sentences up to max characters; falls back to a word boundary with an ellipsis.</summary>
    internal static string Shorten(string text, int max)
    {
        text = Regex.Replace(text ?? string.Empty, @"\s+", " ").Trim();
        if (text.Length <= max) return text;

        var cut = text[..max];
        var lastStop = Math.Max(cut.LastIndexOf(". ", StringComparison.Ordinal), cut.LastIndexOf('.'));
        if (lastStop > max * 0.45) return cut[..(lastStop + 1)];

        var space = cut.LastIndexOf(' ');
        return (space > 0 ? cut[..space] : cut).TrimEnd(',', ';', ':', ' ') + "…";
    }
}
