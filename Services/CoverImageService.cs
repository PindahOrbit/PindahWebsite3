using SkiaSharp;

namespace PindahWebsite3.Services;

/// <summary>
/// Draws a branded cover card (JPEG) for a post: used on the site and attached to social posts.
/// Sizes: "og" 1200x630 (LinkedIn, Facebook, X) and "square" 1080x1080 (Instagram).
/// </summary>
public static class CoverImageService
{
    private static readonly SKColor Ink = SKColor.Parse("#0d1b2a");
    private static readonly SKColor Accent = SKColor.Parse("#0b57d0");
    private static readonly SKColor Soft = SKColor.Parse("#8db4ff");

    public static byte[] Render(string title, string kicker, bool square)
    {
        var width = square ? 1080 : 1200;
        var height = square ? 1080 : 630;
        using var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(Ink);

        // Quiet geometric motif: large soft circles and a thin accent bar.
        using (var circle = new SKPaint { IsAntialias = true, Color = Accent.WithAlpha(70) })
        {
            canvas.DrawCircle(width - 80, 40, height * 0.42f, circle);
        }

        using (var circle2 = new SKPaint { IsAntialias = true, Color = Soft.WithAlpha(28) })
        {
            canvas.DrawCircle(width * 0.12f, height + 40, height * 0.36f, circle2);
        }

        using (var bar = new SKPaint { Color = Accent })
        {
            canvas.DrawRect(new SKRect(72, 72, 72 + 96, 80), bar);
        }

        var serif = SKTypeface.FromFamilyName("Georgia", SKFontStyle.Bold) ?? SKTypeface.Default;
        var sans = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold) ?? SKTypeface.Default;

        using (var kickerPaint = new SKPaint { IsAntialias = true, Color = Soft, Typeface = sans, TextSize = square ? 30 : 26 })
        {
            canvas.DrawText(kicker.ToUpperInvariant(), 72, 130, kickerPaint);
        }

        var maxWidth = width - 144f;
        var size = square ? 84f : 70f;
        List<string> lines;
        using var titlePaint = new SKPaint { IsAntialias = true, Color = SKColors.White, Typeface = serif };
        while (true)
        {
            titlePaint.TextSize = size;
            lines = Wrap(title, titlePaint, maxWidth);
            var maxLines = square ? 8 : 5;
            if (lines.Count <= maxLines || size <= 40)
            {
                break;
            }

            size -= 4;
        }

        var y = 130 + size * 1.5f;
        foreach (var line in lines)
        {
            canvas.DrawText(line, 72, y, titlePaint);
            y += size * 1.22f;
        }

        using (var brand = new SKPaint { IsAntialias = true, Color = SKColors.White, Typeface = serif, TextSize = 40 })
        {
            canvas.DrawText("Pindah.", 72, height - 64, brand);
        }

        using (var site = new SKPaint { IsAntialias = true, Color = Soft, Typeface = sans, TextSize = 26 })
        {
            var text = "pindah.org";
            canvas.DrawText(text, width - 72 - site.MeasureText(text), height - 66, site);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, 90);
        return data.ToArray();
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
                if (current.Length > 0)
                {
                    lines.Add(current);
                }

                current = word;
            }
        }

        if (current.Length > 0)
        {
            lines.Add(current);
        }

        return lines;
    }
}
