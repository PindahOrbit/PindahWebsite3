using SkiaSharp;

namespace PindahWebsite3.Services;

public enum SlideKind { Cover, Point, Cta }

/// <summary>One Instagram carousel slide (1080x1350, 4:5). Scene picks the illustration drawn on it.</summary>
public sealed record SlideSpec(
    SlideKind Kind,
    string Title,
    string Body,
    string Kicker,
    string Scene,
    int Number,
    int Total,
    string? LogoPath = null,
    string? Sub = null,
    string? PhotoPath = null);

/// <summary>Draws branded carousel slides with vector illustrations (no stock photos, nothing to license).</summary>
public static class SocialCardRenderer
{
    /// <summary>wwwroot folder, set at startup; PhotoPath on a slide is relative to it.</summary>
    public static string PhotoRoot { get; set; } = string.Empty;

    public const int W = 1080;
    public const int H = 1350;

    private static readonly SKColor Ink = SKColor.Parse("#0d1b2a");
    private static readonly SKColor Deep = SKColor.Parse("#0a2f6b");
    private static readonly SKColor Accent = SKColor.Parse("#0b57d0");
    private static readonly SKColor Soft = SKColor.Parse("#8db4ff");
    private static readonly SKColor Amber = SKColor.Parse("#ffb84d");
    private static readonly SKColor Paper = SKColor.Parse("#f6f4ee");
    private static readonly SKColor Body = SKColor.Parse("#3b4756");

    private static readonly SKTypeface Serif = SKTypeface.FromFamilyName("Georgia", SKFontStyle.Bold) ?? SKTypeface.Default;
    private static readonly SKTypeface SansBold = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold) ?? SKTypeface.Default;
    private static readonly SKTypeface Sans = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Normal) ?? SKTypeface.Default;

    public static byte[] Render(SlideSpec s)
    {
        using var bitmap = new SKBitmap(W, H);
        using var canvas = new SKCanvas(bitmap);

        switch (s.Kind)
        {
            case SlideKind.Cover: DrawCover(canvas, s); break;
            case SlideKind.Cta: DrawCta(canvas, s); break;
            default: DrawPoint(canvas, s); break;
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, 90);
        return data.ToArray();
    }

    // ---------- slide layouts ----------

    private static void DrawCover(SKCanvas c, SlideSpec s)
    {
        DarkBackground(c);
        var photoCover = s.PhotoPath != null && s.LogoPath == null && DrawFullBleedPhoto(c, s.PhotoPath);

        using (var bar = new SKPaint { Color = Amber, IsAntialias = true })
        {
            c.DrawRoundRect(new SKRect(72, 92, 72 + 96, 100), 4, 4, bar);
        }

        Text(c, s.Kicker.ToUpperInvariant(), 72, 150, SansBold, 30, Soft);

        var titleBottom = TextBlock(c, s.Title, 72, 190, W - 144, Serif, 92, 56, SKColors.White, 1.18f, 6);

        if (s.LogoPath != null)
        {
            // Logo card sits right under the name; the caption below it stays clear of the footer.
            var top = titleBottom + 56;
            var panel = new SKRect(72, top, W - 72, Math.Min(top + 560, 1060));
            DrawLogoCard(c, panel, s.LogoPath);
            if (!string.IsNullOrWhiteSpace(s.Sub))
            {
                TextBlock(c, s.Sub!, 72, panel.Bottom + 34, W - 144, SansBold, 38, 28, SKColors.White, 1.25f, 2);
            }
        }
        else if (!photoCover)
        {
            IllustrationPainter.Draw(c, s.Scene, new SKRect(72, Math.Max(titleBottom + 30, 700), W - 72, 1196));
        }

        Footer(c, s, dark: true, showSwipe: true);
    }

    private static void DrawPoint(SKCanvas c, SlideSpec s)
    {
        c.Clear(Paper);
        using (var blob = new SKPaint { Color = Accent.WithAlpha(18), IsAntialias = true })
        {
            c.DrawCircle(W - 40, H - 120, 300, blob);
        }

        var panel = new SKRect(72, 72, W - 72, 640);
        if (s.PhotoPath == null || !DrawPhotoPanel(c, panel, s.PhotoPath))
        {
            IllustrationPainter.Draw(c, s.Scene, panel);
        }

        // Number chip overlapping the panel edge.
        using (var chip = new SKPaint { Color = Amber, IsAntialias = true })
        {
            c.DrawCircle(72 + 62, 640, 54, chip);
        }

        Text(c, s.Number.ToString("00"), 72 + 62, 640 + 17, SansBold, 48, Ink, center: true);

        var y = TextBlock(c, s.Title, 72, 760, W - 144, Serif, 64, 44, Ink, 1.16f, 3);
        TextBlock(c, s.Body, 72, y + 22, W - 144, Sans, 38, 30, Body, 1.38f, 7);

        Footer(c, s, dark: false, showSwipe: true);
    }

    private static void DrawCta(SKCanvas c, SlideSpec s)
    {
        DarkBackground(c);
        var panel = new SKRect(72, 92, W - 72, 560);
        IllustrationPainter.Draw(c, s.Scene, panel);

        var y = TextBlock(c, s.Title, 72, 650, W - 144, Serif, 78, 52, SKColors.White, 1.16f, 4);
        y = TextBlock(c, s.Body, 72, y + 18, W - 144, Sans, 38, 30, Soft, 1.38f, 4);

        var btn = new SKRect(72, Math.Min(y + 50, 1090), W - 72, Math.Min(y + 50, 1090) + 112);
        using (var fill = new SKPaint { Color = Amber, IsAntialias = true })
        {
            c.DrawRoundRect(btn, 56, 56, fill);
        }

        Text(c, s.Sub ?? "pindah.org", btn.MidX, btn.MidY + 16, SansBold, 46, Ink, center: true);
        Footer(c, s, dark: true, showSwipe: false);
    }

    // ---------- photos ----------

    private static SKBitmap? LoadPhoto(string relative)
    {
        try
        {
            var full = Path.GetFullPath(Path.Combine(PhotoRoot, relative.Replace('/', Path.DirectorySeparatorChar)));
            return full.StartsWith(Path.GetFullPath(PhotoRoot), StringComparison.OrdinalIgnoreCase) && File.Exists(full)
                ? SKBitmap.Decode(full) : null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Draws the photo to cover the rect (centre-cropped).</summary>
    private static void DrawCover(SKCanvas c, SKBitmap photo, SKRect dest)
    {
        var scale = Math.Max(dest.Width / photo.Width, dest.Height / photo.Height);
        var w = photo.Width * scale;
        var h = photo.Height * scale;
        var target = new SKRect(dest.MidX - w / 2, dest.MidY - h / 2, dest.MidX + w / 2, dest.MidY + h / 2);
        using var paint = new SKPaint { IsAntialias = true, FilterQuality = SKFilterQuality.High };
        c.Save();
        c.ClipRect(dest);
        c.DrawBitmap(photo, target, paint);
        c.Restore();
    }

    private static bool DrawFullBleedPhoto(SKCanvas c, string relative)
    {
        using var photo = LoadPhoto(relative);
        if (photo == null) return false;

        DrawCover(c, photo, new SKRect(0, 0, W, H));
        using var shader = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(0, H),
            new[] { Ink.WithAlpha(235), Ink.WithAlpha(150), Ink.WithAlpha(215) }, new[] { 0f, 0.55f, 1f }, SKShaderTileMode.Clamp);
        using var overlay = new SKPaint { Shader = shader };
        c.DrawRect(0, 0, W, H, overlay);
        return true;
    }

    private static bool DrawPhotoPanel(SKCanvas c, SKRect r, string relative)
    {
        using var photo = LoadPhoto(relative);
        if (photo == null) return false;

        c.Save();
        c.ClipRoundRect(new SKRoundRect(r, 44, 44), SKClipOperation.Intersect, true);
        DrawCover(c, photo, r);
        using var shader = SKShader.CreateLinearGradient(new SKPoint(0, r.Top), new SKPoint(0, r.Bottom),
            new[] { SKColors.Transparent, Ink.WithAlpha(120) }, null, SKShaderTileMode.Clamp);
        using var shade = new SKPaint { Shader = shader };
        c.DrawRect(r, shade);
        c.Restore();
        return true;
    }

    // ---------- shared pieces ----------

    private static void DarkBackground(SKCanvas c)
    {
        using var shader = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(W, H),
            new[] { Ink, Deep }, null, SKShaderTileMode.Clamp);
        using var paint = new SKPaint { Shader = shader };
        c.DrawRect(0, 0, W, H, paint);

        using var halo = new SKPaint { Color = Accent.WithAlpha(60), IsAntialias = true };
        c.DrawCircle(W - 40, 80, 420, halo);
        using var halo2 = new SKPaint { Color = Soft.WithAlpha(22), IsAntialias = true };
        c.DrawCircle(80, H + 40, 380, halo2);
    }

    private static void Footer(SKCanvas c, SlideSpec s, bool dark, bool showSwipe)
    {
        var fg = dark ? SKColors.White : Ink;
        var muted = dark ? Soft : SKColor.Parse("#6b7787");
        Text(c, "Pindah.", 72, H - 62, Serif, 44, fg);

        // progress dots
        var total = Math.Max(s.Total, 1);
        var dot = 12f;
        var gap = 12f;
        var width = total * dot + (total - 1) * gap;
        var x = (W - width) / 2f;
        for (var i = 1; i <= total; i++)
        {
            using var p = new SKPaint { IsAntialias = true, Color = i == s.Number ? (dark ? Amber : Accent) : muted.WithAlpha(110) };
            c.DrawCircle(x + dot / 2, H - 72, i == s.Number ? 8 : 6, p);
            x += dot + gap;
        }

        if (showSwipe)
        {
            var label = "Swipe";
            using var paint = new SKPaint { IsAntialias = true, Typeface = SansBold, TextSize = 30, Color = muted };
            var w = paint.MeasureText(label);
            var right = W - 72f;
            c.DrawText(label, right - w - 44, H - 60, paint);
            using var arrow = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 5, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, Color = muted };
            using var path = new SKPath();
            path.MoveTo(right - 34, H - 70);
            path.LineTo(right - 4, H - 70);
            path.MoveTo(right - 16, H - 82);
            path.LineTo(right - 4, H - 70);
            path.LineTo(right - 16, H - 58);
            c.DrawPath(path, arrow);
        }
        else
        {
            Text(c, "@pindah.zw", W - 72, H - 60, SansBold, 30, muted, right: true);
        }
    }

    private static void DrawLogoCard(SKCanvas c, SKRect r, string logoPath)
    {
        using var shadow = new SKPaint
        {
            IsAntialias = true,
            Color = SKColor.Parse("#f4f3ee"),
            ImageFilter = SKImageFilter.CreateDropShadow(0, 14, 24, 24, SKColors.Black.WithAlpha(90))
        };
        c.DrawRoundRect(r, 48, 48, shadow);

        try
        {
            using var logo = SKBitmap.Decode(logoPath);
            if (logo != null)
            {
                var pad = 48f;
                var box = new SKRect(r.Left + pad, r.Top + pad, r.Right - pad, r.Bottom - pad);
                var scale = Math.Min(box.Width / logo.Width, box.Height / logo.Height);
                var w = logo.Width * scale;
                var h = logo.Height * scale;
                var dest = new SKRect(box.MidX - w / 2, box.MidY - h / 2, box.MidX + w / 2, box.MidY + h / 2);
                using var paint = new SKPaint { IsAntialias = true, FilterQuality = SKFilterQuality.High, BlendMode = SKBlendMode.Multiply };
                c.DrawBitmap(logo, dest, paint);
            }
        }
        catch
        {
            // A missing logo just leaves the white card; the title still carries the slide.
        }
    }

    // ---------- text helpers ----------

    internal static void Text(SKCanvas c, string text, float x, float baseline, SKTypeface face, float size, SKColor color, bool center = false, bool right = false)
    {
        using var paint = new SKPaint { IsAntialias = true, Typeface = face, TextSize = size, Color = color };
        if (center) x -= paint.MeasureText(text) / 2;
        if (right) x -= paint.MeasureText(text);
        c.DrawText(text, x, baseline, paint);
    }

    /// <summary>Wraps text into the box, shrinking the font until it fits maxLines. Returns the y below the last line.</summary>
    internal static float TextBlock(SKCanvas c, string text, float x, float top, float maxWidth, SKTypeface face, float startSize, float minSize, SKColor color, float lineHeight, int maxLines)
    {
        using var paint = new SKPaint { IsAntialias = true, Typeface = face, Color = color };
        var size = startSize;
        List<string> lines;
        while (true)
        {
            paint.TextSize = size;
            lines = Wrap(text, paint, maxWidth);
            if (lines.Count <= maxLines || size <= minSize) break;
            size -= 2;
        }

        if (lines.Count > maxLines)
        {
            lines = lines.Take(maxLines).ToList();
            var last = lines[^1].TrimEnd('.', ',', ' ');
            while (last.Length > 1 && paint.MeasureText(last + "…") > maxWidth) last = last[..^1];
            lines[^1] = last + "…";
        }

        var y = top + size;
        foreach (var line in lines)
        {
            c.DrawText(line, x, y, paint);
            y += size * lineHeight;
        }

        return y - size * lineHeight + size * 0.35f;
    }

    private static List<string> Wrap(string text, SKPaint paint, float maxWidth)
    {
        var lines = new List<string>();
        var current = string.Empty;
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var candidate = current.Length == 0 ? word : current + " " + word;
            if (paint.MeasureText(candidate) <= maxWidth)
            {
                current = candidate;
            }
            else
            {
                if (current.Length > 0) lines.Add(current);
                current = word;
            }
        }

        if (current.Length > 0) lines.Add(current);
        return lines;
    }
}
