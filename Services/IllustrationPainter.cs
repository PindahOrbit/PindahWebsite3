using SkiaSharp;

namespace PindahWebsite3.Services;

/// <summary>Flat vector scenes for social slides, drawn with Skia so they are always on-brand and royalty free.</summary>
public static class IllustrationPainter
{
    private static readonly SKColor Ink = SKColor.Parse("#0d1b2a");
    private static readonly SKColor Deep = SKColor.Parse("#0a2f6b");
    private static readonly SKColor Accent = SKColor.Parse("#0b57d0");
    private static readonly SKColor Soft = SKColor.Parse("#8db4ff");
    private static readonly SKColor Amber = SKColor.Parse("#ffb84d");
    private static readonly SKColor Teal = SKColor.Parse("#2dd4bf");
    private static readonly SKColor White = SKColors.White;

    public static readonly string[] Scenes = { "dashboard", "network", "route", "pill", "shield", "invoice", "growth", "book", "stock" };

    /// <summary>Chooses a scene from the words on the slide; falls back to a rotating default.</summary>
    public static string Pick(string text, int salt)
    {
        var t = (text ?? string.Empty).ToLowerInvariant();
        (string Scene, string[] Words)[] map =
        {
            ("route", new[] { "deliver", "route", "logistic", "trip", "fleet", "driver", "dispatch" }),
            ("pill", new[] { "pharmac", "medicine", "patient", "dispens", "clinic", "health", "prescri", "claim", "hospital", "medical" }),
            ("stock", new[] { "stock", "inventory", "warehouse", "batch", "expiry", "supply", "procure" }),
            ("network", new[] { "branch", "sync", "integrat", "connect", "multi-", "across" }),
            ("shield", new[] { "secur", "audit", "backup", "server", "replicat", "risk", "compliance", "regulat", "zimra" }),
            ("invoice", new[] { "invoice", "quot", "job card", "billing", "payroll", "tax", "ledger", "account" }),
            ("book", new[] { "school", "student", "learn", "feed", "agricult", "universit", "teach" }),
            ("growth", new[] { "grow", "profit", "cost", "revenue", "sales", "margin", "cash" }),
            ("dashboard", new[] { "report", "dashboard", "data", "analytic", "insight", "decision" }),
        };

        foreach (var (scene, words) in map)
        {
            if (words.Any(w => t.Contains(w))) return scene;
        }

        return Scenes[Math.Abs(salt) % Scenes.Length];
    }

    public static void Draw(SKCanvas c, string scene, SKRect r)
    {
        c.Save();
        var clip = new SKRoundRect(r, 44, 44);
        c.ClipRoundRect(clip, SKClipOperation.Intersect, true);

        using (var shader = SKShader.CreateLinearGradient(new SKPoint(r.Left, r.Top), new SKPoint(r.Right, r.Bottom),
                   new[] { Accent, Deep }, null, SKShaderTileMode.Clamp))
        using (var bg = new SKPaint { Shader = shader })
        {
            c.DrawRect(r, bg);
        }

        // Soft background rings give every scene depth.
        using (var ring = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2, Color = White.WithAlpha(28) })
        {
            for (var i = 1; i <= 4; i++) c.DrawCircle(r.Right - 80, r.Top + 40, 110f * i, ring);
        }

        using (var dots = new SKPaint { IsAntialias = true, Color = White.WithAlpha(34) })
        {
            for (var gx = 0; gx < 8; gx++)
                for (var gy = 0; gy < 4; gy++)
                    c.DrawCircle(r.Left + 40 + gx * 26, r.Bottom - 40 - gy * 26, 3, dots);
        }

        // Scenes are designed for a 568px-tall panel; shrink them to fit shorter panels instead of clipping.
        var fit = Math.Min(1f, r.Height / 568f);
        if (fit < 1f)
        {
            c.Translate(r.MidX, r.MidY);
            c.Scale(fit);
            c.Translate(-r.MidX, -r.MidY);
            var halfW = r.Width / 2f / fit;
            var halfH = r.Height / 2f / fit;
            r = new SKRect(r.MidX - halfW, r.MidY - halfH, r.MidX + halfW, r.MidY + halfH);
        }

        switch (scene)
        {
            case "network": Network(c, r); break;
            case "route": Route(c, r); break;
            case "pill": Pill(c, r); break;
            case "shield": Shield(c, r); break;
            case "invoice": Invoice(c, r); break;
            case "growth": Growth(c, r); break;
            case "book": Book(c, r); break;
            case "stock": Stock(c, r); break;
            default: Dashboard(c, r); break;
        }

        c.Restore();
    }

    // ---------- helpers ----------

    private static SKPaint Fill(SKColor color) => new() { IsAntialias = true, Color = color };

    private static SKPaint Stroke(SKColor color, float w) =>
        new() { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = w, Color = color, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round };

    private static void Card(SKCanvas c, SKRect rect, float radius = 28, SKColor? color = null)
    {
        using var paint = new SKPaint
        {
            IsAntialias = true,
            Color = color ?? White,
            ImageFilter = SKImageFilter.CreateDropShadow(0, 10, 16, 16, SKColors.Black.WithAlpha(70))
        };
        c.DrawRoundRect(rect, radius, radius, paint);
    }

    private static void Line(SKCanvas c, float x1, float y1, float x2, float y2, SKColor color, float w)
    {
        using var p = Stroke(color, w);
        c.DrawLine(x1, y1, x2, y2, p);
    }

    // ---------- scenes ----------

    private static void Dashboard(SKCanvas c, SKRect r)
    {
        var cx = r.MidX;
        var cy = r.MidY;
        // main chart card
        var big = new SKRect(cx - 360, cy - 200, cx + 60, cy + 170);
        Card(c, big);
        using (var tp = Fill(Ink.WithAlpha(230))) c.DrawRoundRect(new SKRect(big.Left + 30, big.Top + 30, big.Left + 170, big.Top + 46), 8, 8, tp);
        var heights = new[] { 80f, 130f, 100f, 180f, 150f, 230f };
        for (var i = 0; i < heights.Length; i++)
        {
            var x = big.Left + 40 + i * 62;
            using var bar = Fill(i == heights.Length - 1 ? Amber : Accent.WithAlpha((byte)(i % 2 == 0 ? 255 : 170)));
            c.DrawRoundRect(new SKRect(x, big.Bottom - 30 - heights[i], x + 40, big.Bottom - 30), 10, 10, bar);
        }

        // donut card
        var donut = new SKRect(cx + 90, cy - 200, cx + 360, cy - 20);
        Card(c, donut);
        using (var track = Stroke(SKColor.Parse("#e6eefc"), 26)) c.DrawCircle(donut.MidX, donut.MidY, 56, track);
        using (var arc = Stroke(Amber, 26))
        {
            using var path = new SKPath();
            path.AddArc(new SKRect(donut.MidX - 56, donut.MidY - 56, donut.MidX + 56, donut.MidY + 56), -90, 240);
            c.DrawPath(path, arc);
        }

        // list card
        var list = new SKRect(cx + 90, cy + 10, cx + 360, cy + 170);
        Card(c, list);
        for (var i = 0; i < 3; i++)
        {
            var y = list.Top + 30 + i * 42;
            using var dot = Fill(i == 0 ? Teal : i == 1 ? Amber : Accent);
            c.DrawCircle(list.Left + 32, y + 8, 9, dot);
            using var ln = Fill(Ink.WithAlpha(60));
            c.DrawRoundRect(new SKRect(list.Left + 56, y, list.Right - 30 - i * 24, y + 16), 8, 8, ln);
        }
    }

    private static void Network(SKCanvas c, SKRect r)
    {
        var hub = new SKPoint(r.MidX, r.MidY);
        var nodes = new List<SKPoint>();
        for (var i = 0; i < 6; i++)
        {
            var a = (float)(Math.PI * 2 * i / 6 - Math.PI / 2);
            nodes.Add(new SKPoint(hub.X + 300 * MathF.Cos(a), hub.Y + 175 * MathF.Sin(a)));
        }

        foreach (var n in nodes) Line(c, hub.X, hub.Y, n.X, n.Y, White.WithAlpha(110), 4);
        for (var i = 0; i < nodes.Count; i++)
        {
            var n = nodes[i];
            var next = nodes[(i + 1) % nodes.Count];
            Line(c, n.X, n.Y, next.X, next.Y, White.WithAlpha(40), 3);
        }

        using (var glow = Fill(Amber.WithAlpha(60))) c.DrawCircle(hub.X, hub.Y, 100, glow);
        using (var core = new SKPaint { IsAntialias = true, Color = Amber, ImageFilter = SKImageFilter.CreateDropShadow(0, 8, 12, 12, SKColors.Black.WithAlpha(80)) })
            c.DrawCircle(hub.X, hub.Y, 62, core);
        using (var mark = Stroke(Ink, 8)) c.DrawCircle(hub.X, hub.Y, 24, mark);

        for (var i = 0; i < nodes.Count; i++)
        {
            var n = nodes[i];
            using var halo = Fill(White.WithAlpha(40));
            c.DrawCircle(n.X, n.Y, 52, halo);
            using var body = new SKPaint { IsAntialias = true, Color = White, ImageFilter = SKImageFilter.CreateDropShadow(0, 6, 8, 8, SKColors.Black.WithAlpha(70)) };
            c.DrawCircle(n.X, n.Y, 38, body);
            using var inner = Fill(i % 2 == 0 ? Accent : Teal);
            c.DrawCircle(n.X, n.Y, 16, inner);
        }
    }

    private static void Route(SKCanvas c, SKRect r)
    {
        var a = new SKPoint(r.Left + 170, r.Bottom - 130);
        var b = new SKPoint(r.Right - 170, r.Top + 150);
        using var path = new SKPath();
        path.MoveTo(a);
        path.CubicTo(r.Left + 420, r.Bottom - 40, r.MidX + 80, r.MidY + 40, b.X - 140, b.Y + 90);
        path.CubicTo(b.X - 60, b.Y + 60, b.X - 20, b.Y + 40, b.X, b.Y);
        using (var dash = Stroke(White.WithAlpha(190), 8))
        {
            dash.PathEffect = SKPathEffect.CreateDash(new[] { 26f, 20f }, 0);
            c.DrawPath(path, dash);
        }

        Pin(c, a, Teal);
        Pin(c, b, Amber);

        // truck mid-route
        var t = new SKPoint(r.MidX - 40, r.MidY + 20);
        using (var cargo = new SKPaint { IsAntialias = true, Color = White, ImageFilter = SKImageFilter.CreateDropShadow(0, 8, 10, 10, SKColors.Black.WithAlpha(80)) })
            c.DrawRoundRect(new SKRect(t.X - 90, t.Y - 62, t.X + 40, t.Y + 26), 14, 14, cargo);
        using (var cab = Fill(Amber)) c.DrawRoundRect(new SKRect(t.X + 46, t.Y - 30, t.X + 112, t.Y + 26), 12, 12, cab);
        using (var win = Fill(Ink.WithAlpha(200))) c.DrawRoundRect(new SKRect(t.X + 76, t.Y - 20, t.X + 102, t.Y), 6, 6, win);
        using (var cross = Stroke(Accent, 9)) { c.DrawLine(t.X - 25, t.Y - 36, t.X - 25, t.Y + 4, cross); c.DrawLine(t.X - 45, t.Y - 16, t.X - 5, t.Y - 16, cross); }
        foreach (var wx in new[] { t.X - 55, t.X + 18, t.X + 86 })
        {
            using var tyre = Fill(Ink);
            c.DrawCircle(wx, t.Y + 30, 17, tyre);
            using var hub = Fill(Soft);
            c.DrawCircle(wx, t.Y + 30, 7, hub);
        }

        // speed lines
        for (var i = 0; i < 3; i++) Line(c, t.X - 130 - i * 22, t.Y - 20 + i * 22, t.X - 100 - i * 22, t.Y - 20 + i * 22, White.WithAlpha(120), 6);
    }

    private static void Pin(SKCanvas c, SKPoint p, SKColor color)
    {
        using var halo = Fill(color.WithAlpha(70));
        c.DrawCircle(p.X, p.Y, 56, halo);
        using var path = new SKPath();
        path.MoveTo(p.X, p.Y + 40);
        path.CubicTo(p.X - 52, p.Y - 4, p.X - 40, p.Y - 56, p.X, p.Y - 56);
        path.CubicTo(p.X + 40, p.Y - 56, p.X + 52, p.Y - 4, p.X, p.Y + 40);
        using var body = new SKPaint { IsAntialias = true, Color = color, ImageFilter = SKImageFilter.CreateDropShadow(0, 6, 8, 8, SKColors.Black.WithAlpha(80)) };
        c.DrawPath(path, body);
        using var hole = Fill(White);
        c.DrawCircle(p.X, p.Y - 14, 14, hole);
    }

    private static void Pill(SKCanvas c, SKRect r)
    {
        // prescription card
        var card = new SKRect(r.MidX - 340, r.MidY - 190, r.MidX - 20, r.MidY + 190);
        Card(c, card);
        using (var rx = new SKPaint { IsAntialias = true, Typeface = SKTypeface.FromFamilyName("Georgia", SKFontStyle.BoldItalic), TextSize = 96, Color = Accent })
            c.DrawText("Rx", card.Left + 36, card.Top + 110, rx);
        for (var i = 0; i < 4; i++)
        {
            using var ln = Fill(Ink.WithAlpha((byte)(i == 0 ? 90 : 45)));
            c.DrawRoundRect(new SKRect(card.Left + 36, card.Top + 150 + i * 40, card.Right - 36 - (i % 2) * 50, card.Top + 164 + i * 40), 7, 7, ln);
        }

        using (var tick = Fill(Teal)) c.DrawCircle(card.Right - 52, card.Bottom - 52, 28, tick);
        using (var ck = Stroke(White, 7)) { using var p = new SKPath(); p.MoveTo(card.Right - 66, card.Bottom - 52); p.LineTo(card.Right - 54, card.Bottom - 40); p.LineTo(card.Right - 36, card.Bottom - 66); c.DrawPath(p, ck); }

        // capsule
        c.Save();
        c.Translate(r.MidX + 190, r.MidY - 10);
        c.RotateDegrees(-32);
        var left = new SKRect(-150, -62, 0, 62);
        var right = new SKRect(0, -62, 150, 62);
        using (var l = new SKPaint { IsAntialias = true, Color = White, ImageFilter = SKImageFilter.CreateDropShadow(0, 10, 12, 12, SKColors.Black.WithAlpha(90)) })
            c.DrawRoundRect(new SKRect(-150, -62, 150, 62), 62, 62, l);
        using (var half = Fill(Amber))
        {
            c.Save();
            c.ClipRect(right);
            c.DrawRoundRect(new SKRect(-150, -62, 150, 62), 62, 62, half);
            c.Restore();
        }

        using (var gloss = Fill(White.WithAlpha(120))) c.DrawRoundRect(new SKRect(-120, -42, 100, -28), 7, 7, gloss);
        c.Restore();

        // medical cross + bubbles
        using (var plus = Stroke(Teal, 16)) { c.DrawLine(r.Right - 120, r.Top + 90, r.Right - 120, r.Top + 150, plus); c.DrawLine(r.Right - 150, r.Top + 120, r.Right - 90, r.Top + 120, plus); }
        using (var b1 = Fill(White.WithAlpha(60))) { c.DrawCircle(r.MidX + 20, r.Bottom - 70, 22, b1); c.DrawCircle(r.MidX + 330, r.Bottom - 100, 14, b1); }
    }

    private static void Shield(SKCanvas c, SKRect r)
    {
        var cx = r.MidX;
        var cy = r.MidY;
        using (var ring = Stroke(White.WithAlpha(60), 4))
        {
            c.DrawCircle(cx, cy, 190, ring);
            c.DrawCircle(cx, cy, 250, ring);
        }

        using var path = new SKPath();
        path.MoveTo(cx, cy - 170);
        path.CubicTo(cx + 70, cy - 120, cx + 130, cy - 110, cx + 140, cy - 110);
        path.CubicTo(cx + 140, cy + 20, cx + 100, cy + 110, cx, cy + 175);
        path.CubicTo(cx - 100, cy + 110, cx - 140, cy + 20, cx - 140, cy - 110);
        path.CubicTo(cx - 130, cy - 110, cx - 70, cy - 120, cx, cy - 170);
        path.Close();
        using (var body = new SKPaint { IsAntialias = true, Color = White, ImageFilter = SKImageFilter.CreateDropShadow(0, 12, 16, 16, SKColors.Black.WithAlpha(90)) })
            c.DrawPath(path, body);

        c.Save();
        c.ClipPath(path);
        using (var half = Fill(Accent.WithAlpha(40))) c.DrawRect(new SKRect(cx, cy - 180, cx + 150, cy + 190), half);
        c.Restore();

        using (var tick = Stroke(Teal, 22))
        {
            using var p = new SKPath();
            p.MoveTo(cx - 62, cy + 6);
            p.LineTo(cx - 14, cy + 56);
            p.LineTo(cx + 66, cy - 46);
            c.DrawPath(p, tick);
        }

        // server stacks on either side
        foreach (var sx in new[] { r.Left + 120, r.Right - 260 })
        {
            for (var i = 0; i < 3; i++)
            {
                var y = r.MidY - 80 + i * 60;
                Card(c, new SKRect(sx, y, sx + 140, y + 44), 12, White.WithAlpha(230));
                using var led = Fill(i == 1 ? Amber : Teal);
                c.DrawCircle(sx + 24, y + 22, 8, led);
                using var ln = Fill(Ink.WithAlpha(55));
                c.DrawRoundRect(new SKRect(sx + 48, y + 17, sx + 118, y + 27), 5, 5, ln);
            }
        }
    }

    private static void Invoice(SKCanvas c, SKRect r)
    {
        var doc = new SKRect(r.MidX - 190, r.MidY - 215, r.MidX + 130, r.MidY + 215);
        Card(c, doc, 24);
        using (var head = Fill(Accent)) c.DrawRoundRect(new SKRect(doc.Left + 30, doc.Top + 30, doc.Left + 150, doc.Top + 56), 8, 8, head);
        for (var i = 0; i < 5; i++)
        {
            var y = doc.Top + 100 + i * 46;
            using var a = Fill(Ink.WithAlpha(50));
            c.DrawRoundRect(new SKRect(doc.Left + 30, y, doc.Left + 170, y + 14), 7, 7, a);
            using var b = Fill(Ink.WithAlpha(90));
            c.DrawRoundRect(new SKRect(doc.Right - 100, y, doc.Right - 30, y + 14), 7, 7, b);
        }

        Line(c, doc.Left + 30, doc.Bottom - 100, doc.Right - 30, doc.Bottom - 100, Ink.WithAlpha(60), 3);
        using (var tot = Fill(Amber)) c.DrawRoundRect(new SKRect(doc.Right - 170, doc.Bottom - 74, doc.Right - 30, doc.Bottom - 38), 12, 12, tot);

        // stamp
        c.Save();
        c.Translate(r.MidX + 190, r.MidY + 70);
        c.RotateDegrees(-14);
        using (var ring = Stroke(Teal, 9)) c.DrawCircle(0, 0, 86, ring);
        using (var ring2 = Stroke(Teal.WithAlpha(120), 3)) c.DrawCircle(0, 0, 70, ring2);
        using (var tp = new SKPaint { IsAntialias = true, Typeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold), TextSize = 46, Color = Teal })
            c.DrawText("PAID", -tp.MeasureText("PAID") / 2, 16, tp);
        c.Restore();

        // cog
        DrawGear(c, r.Left + 150, r.Top + 120, 52, White.WithAlpha(170));
        DrawGear(c, r.Left + 235, r.Top + 190, 32, Amber);
    }

    private static void DrawGear(SKCanvas c, float cx, float cy, float rad, SKColor color)
    {
        using var p = Fill(color);
        for (var i = 0; i < 8; i++)
        {
            c.Save();
            c.Translate(cx, cy);
            c.RotateDegrees(i * 45);
            c.DrawRoundRect(new SKRect(-rad * 0.2f, -rad * 1.28f, rad * 0.2f, -rad * 0.8f), 4, 4, p);
            c.Restore();
        }

        c.DrawCircle(cx, cy, rad, p);
        using var hole = Fill(Deep);
        c.DrawCircle(cx, cy, rad * 0.42f, hole);
    }

    private static void Growth(SKCanvas c, SKRect r)
    {
        var baseY = r.Bottom - 90;
        var heights = new[] { 90f, 150f, 130f, 230f, 300f };
        var left = r.Left + 150;
        var pts = new List<SKPoint>();
        for (var i = 0; i < heights.Length; i++)
        {
            var x = left + i * 120;
            var rect = new SKRect(x, baseY - heights[i], x + 80, baseY);
            Card(c, rect, 14, i == heights.Length - 1 ? Amber : White.WithAlpha(235));
            pts.Add(new SKPoint(x + 40, baseY - heights[i] - 50));
        }

        using var path = new SKPath();
        path.MoveTo(pts[0]);
        for (var i = 1; i < pts.Count; i++) path.LineTo(pts[i]);
        using (var line = Stroke(Teal, 9)) c.DrawPath(path, line);
        foreach (var p in pts)
        {
            using var dot = Fill(White);
            c.DrawCircle(p.X, p.Y, 14, dot);
            using var inner = Fill(Teal);
            c.DrawCircle(p.X, p.Y, 7, inner);
        }

        var tip = pts[^1];
        using (var arrow = Stroke(Teal, 9))
        {
            c.DrawLine(tip.X, tip.Y, tip.X + 18, tip.Y - 52, arrow);
        }

        using (var coin = new SKPaint { IsAntialias = true, Color = Amber, ImageFilter = SKImageFilter.CreateDropShadow(0, 6, 8, 8, SKColors.Black.WithAlpha(80)) })
            c.DrawCircle(r.Right - 120, r.Top + 120, 52, coin);
        using (var cm = Stroke(Ink, 6)) c.DrawCircle(r.Right - 120, r.Top + 120, 32, cm);
        using (var tp = new SKPaint { IsAntialias = true, Typeface = SKTypeface.FromFamilyName("Georgia", SKFontStyle.Bold), TextSize = 44, Color = Ink })
            c.DrawText("$", r.Right - 120 - tp.MeasureText("$") / 2, r.Top + 135, tp);
    }

    private static void Book(SKCanvas c, SKRect r)
    {
        var cx = r.MidX;
        var cy = r.MidY + 60;
        // open book
        using (var shadow = new SKPaint { IsAntialias = true, Color = White, ImageFilter = SKImageFilter.CreateDropShadow(0, 12, 14, 14, SKColors.Black.WithAlpha(90)) })
        {
            using var left = new SKPath();
            left.MoveTo(cx, cy - 120); left.CubicTo(cx - 90, cy - 160, cx - 230, cy - 150, cx - 300, cy - 110);
            left.LineTo(cx - 300, cy + 130); left.CubicTo(cx - 230, cy + 90, cx - 90, cy + 100, cx, cy + 140); left.Close();
            c.DrawPath(left, shadow);
            using var right = new SKPath();
            right.MoveTo(cx, cy - 120); right.CubicTo(cx + 90, cy - 160, cx + 230, cy - 150, cx + 300, cy - 110);
            right.LineTo(cx + 300, cy + 130); right.CubicTo(cx + 230, cy + 90, cx + 90, cy + 100, cx, cy + 140); right.Close();
            c.DrawPath(right, shadow);
        }

        for (var i = 0; i < 5; i++)
        {
            var y = cy - 80 + i * 36;
            using var a = Fill(Ink.WithAlpha(50));
            c.DrawRoundRect(new SKRect(cx - 250, y, cx - 50 - (i % 2) * 40, y + 12), 6, 6, a);
            using var b = Fill(Ink.WithAlpha(50));
            c.DrawRoundRect(new SKRect(cx + 50, y, cx + 250 - (i % 3) * 30, y + 12), 6, 6, b);
        }

        Line(c, cx, cy - 118, cx, cy + 140, Ink.WithAlpha(60), 4);

        // sprout rising from the book
        using (var stem = Stroke(Teal, 10)) c.DrawLine(cx, cy - 120, cx, cy - 215, stem);
        using (var leaf = Fill(Teal))
        {
            using var l1 = new SKPath(); l1.MoveTo(cx, cy - 190); l1.CubicTo(cx - 90, cy - 230, cx - 100, cy - 290, cx - 30, cy - 300); l1.CubicTo(cx - 10, cy - 250, cx - 10, cy - 220, cx, cy - 190); c.DrawPath(l1, leaf);
            using var l2 = new SKPath(); l2.MoveTo(cx, cy - 215); l2.CubicTo(cx + 90, cy - 255, cx + 100, cy - 315, cx + 30, cy - 325); l2.CubicTo(cx + 10, cy - 275, cx + 10, cy - 245, cx, cy - 215); c.DrawPath(l2, leaf);
        }

        using (var sun = Fill(Amber)) c.DrawCircle(r.Right - 120, r.Top + 110, 46, sun);
    }

    private static void Stock(SKCanvas c, SKRect r)
    {
        var cx = r.MidX;
        var baseY = r.Bottom - 100;
        Crate(c, cx - 330, baseY - 150, 200, 150, White);
        Crate(c, cx - 100, baseY - 150, 200, 150, SKColor.Parse("#dbe7ff"));
        Crate(c, cx + 130, baseY - 150, 200, 150, White);
        Crate(c, cx - 215, baseY - 300, 200, 150, SKColor.Parse("#dbe7ff"));
        Crate(c, cx + 15, baseY - 300, 200, 150, Amber);
        Crate(c, cx - 100, baseY - 450, 200, 150, White);

        // scanner beam + tag
        using (var beam = Fill(Teal.WithAlpha(90))) c.DrawRect(new SKRect(r.Left + 80, r.MidY - 6, r.Right - 80, r.MidY + 6), beam);
        Card(c, new SKRect(r.Right - 250, r.Top + 70, r.Right - 70, r.Top + 150), 18);
        for (var i = 0; i < 14; i++)
        {
            using var bar = Fill(Ink);
            c.DrawRect(new SKRect(r.Right - 232 + i * 11, r.Top + 88, r.Right - 232 + i * 11 + (i % 3 == 0 ? 6 : 3), r.Top + 132), bar);
        }
    }

    private static void Crate(SKCanvas c, float x, float y, float w, float h, SKColor color)
    {
        Card(c, new SKRect(x, y, x + w, y + h), 16, color);
        using var strap = Fill(Ink.WithAlpha(40));
        c.DrawRect(new SKRect(x + w / 2 - 8, y, x + w / 2 + 8, y + h), strap);
        using var label = Fill(Accent.WithAlpha(200));
        c.DrawRoundRect(new SKRect(x + 18, y + h - 50, x + 78, y + h - 24), 6, 6, label);
    }
}
