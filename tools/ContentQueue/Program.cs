using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Npgsql;

// ContentQueue: list and queue posts for the Pindah website CMS (Supabase Postgres).
//
//   dotnet run --project tools/ContentQueue -- list
//   dotnet run --project tools/ContentQueue -- queue <post.json> [--hold]
//
// Reads ConnectionStrings:PindahWebsite3ContextConnection from appsettings.Secrets.json
// (override the path with the CONTENTQUEUE_SECRETS environment variable).
// Posts are inserted as drafts with a publish time; the site publishes them automatically.
// There is deliberately no delete or edit command: change posts in the CMS.

const int CatOffsetHours = 2; // Harare (CAT) is UTC+2 all year

var secretsPath = Environment.GetEnvironmentVariable("CONTENTQUEUE_SECRETS")
    ?? Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "appsettings.Secrets.json"));
if (!File.Exists(secretsPath))
{
    secretsPath = @"F:\Users\Administrator\Documents\GitHub\Operations\PindahWebsite3\appsettings.Secrets.json";
}

var secrets = JsonDocument.Parse(File.ReadAllText(secretsPath));
var cs = secrets.RootElement.GetProperty("ConnectionStrings").GetProperty("PindahWebsite3ContextConnection").GetString()!;
await using var conn = new NpgsqlConnection(cs);
await conn.OpenAsync();

var command = args.Length > 0 ? args[0] : "list";
return command switch
{
    "list" => await ListAsync(),
    "queue" when args.Length > 1 => await QueueAsync(args[1], args.Contains("--hold")),
    _ => Usage()
};

int Usage()
{
    Console.Error.WriteLine("Usage: list | queue <post.json>");
    return 2;
}

static string Cat(DateTime utc) => utc.AddHours(CatOffsetHours).ToString("ddd yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

async Task<int> ListAsync()
{
    Console.WriteLine($"Now (Harare): {Cat(DateTime.UtcNow)}");
    Console.WriteLine("\nQUEUED (publish time, Harare):");
    await using (var q = new NpgsqlCommand(@"SELECT ""ScheduledAt"", ""Slug"", ""Heading"" FROM pindah.""News"" WHERE ""Status"" = 0 AND ""ScheduledAt"" IS NOT NULL ORDER BY ""ScheduledAt""", conn))
    await using (var r = await q.ExecuteReaderAsync())
    {
        var any = false;
        while (await r.ReadAsync())
        {
            any = true;
            Console.WriteLine($"  {Cat(r.GetDateTime(0))} | {r.GetString(1)} | {r.GetString(2)}");
        }

        if (!any) Console.WriteLine("  (none)");
    }

    Console.WriteLine("\nPUBLISHED (latest 60):");
    await using (var q = new NpgsqlCommand(@"SELECT COALESCE(""DatePublished"", ""DateCreated""), ""Slug"", ""Heading"" FROM pindah.""News"" WHERE ""Status"" = 1 ORDER BY 1 DESC LIMIT 60", conn))
    await using (var r = await q.ExecuteReaderAsync())
    {
        var any = false;
        while (await r.ReadAsync())
        {
            any = true;
            Console.WriteLine($"  {Cat(r.GetDateTime(0))} | {r.GetString(1)} | {r.GetString(2)}");
        }

        if (!any) Console.WriteLine("  (none)");
    }

    return 0;
}

// With --hold the post is saved as an unscheduled draft (ScheduledAt stays empty), so nothing publishes until
// someone approves and schedules it in the Pindah Post Monitor app (or the CMS). scheduledAtLocal is then optional.
async Task<int> QueueAsync(string file, bool hold)
{
    var post = JsonDocument.Parse(File.ReadAllText(file)).RootElement;
    string Get(string name) => post.TryGetProperty(name, out var v) ? (v.GetString() ?? string.Empty) : string.Empty;

    var heading = Get("heading").Trim();
    var slug = Get("slug").Trim();
    var content = Get("content").Trim();
    var social = Get("socialText").Trim();
    var whenText = Get("scheduledAtLocal").Trim();

    var errors = new List<string>();
    if (heading.Length is < 20 or > 90) errors.Add($"heading must be 20-90 characters (is {heading.Length})");
    if (!Regex.IsMatch(slug, "^[a-z0-9]+(-[a-z0-9]+)*$") || slug.Length > 70) errors.Add("slug must be lowercase-hyphenated, max 70 characters");
    var words = Regex.Matches(Regex.Replace(content, "<[^>]*>", " "), @"\b[\w'’-]+\b").Count;
    if (words < 900) errors.Add($"content must be at least 900 words (is {words})");
    if (words > 2200) errors.Add($"content must be at most 2200 words (is {words})");
    if (Regex.Matches(content, "<h2", RegexOptions.IgnoreCase).Count < 4) errors.Add("content needs at least 4 <h2> sections");
    if (Regex.IsMatch(content, "<script|<iframe|onerror=|javascript:", RegexOptions.IgnoreCase)) errors.Add("content contains forbidden markup");
    if (!content.Contains("href=\"https://pindah.org", StringComparison.OrdinalIgnoreCase) && !content.Contains("href=\"https://basarx.com", StringComparison.OrdinalIgnoreCase))
        errors.Add("content needs internal links to pindah.org or basarx.com");
    if (social.Length is < 40 or > 230) errors.Add($"socialText must be 40-230 characters (is {social.Length})");
    if (social.Contains("http", StringComparison.OrdinalIgnoreCase)) errors.Add("socialText must not contain a link");
    DateTime local = default;
    if (!hold && !DateTime.TryParse(whenText, CultureInfo.InvariantCulture, DateTimeStyles.None, out local))
        errors.Add("scheduledAtLocal must be like 2026-11-16T07:30:00 (Harare time)");

    DateTime scheduledUtc = default;
    if (errors.Count == 0 && !hold)
    {
        scheduledUtc = DateTime.SpecifyKind(local, DateTimeKind.Unspecified).AddHours(-CatOffsetHours);
        if (scheduledUtc <= DateTime.UtcNow.AddMinutes(30)) errors.Add("scheduledAtLocal must be at least 30 minutes in the future");
    }

    if (errors.Count == 0)
    {
        await using var dup = new NpgsqlCommand(@"SELECT COUNT(*) FROM pindah.""News"" WHERE ""Slug"" = @s", conn);
        dup.Parameters.AddWithValue("s", slug);
        if ((long)(await dup.ExecuteScalarAsync())! > 0) errors.Add($"slug '{slug}' already exists");

        if (!hold)
        {
            await using var slot = new NpgsqlCommand(@"SELECT COUNT(*) FROM pindah.""News"" WHERE ""Status"" = 0 AND ""ScheduledAt"" >= @a AND ""ScheduledAt"" < @b", conn);
            slot.Parameters.AddWithValue("a", scheduledUtc.AddHours(-2));
            slot.Parameters.AddWithValue("b", scheduledUtc.AddHours(2));
            if ((long)(await slot.ExecuteScalarAsync())! > 0) errors.Add("another post is already queued within two hours of that time");
        }
    }

    if (errors.Count > 0)
    {
        Console.Error.WriteLine("NOT QUEUED:");
        foreach (var e in errors) Console.Error.WriteLine("  - " + e);
        return 1;
    }

    string authorId;
    await using (var a = new NpgsqlCommand(@"SELECT ""Id"" FROM pindah.""AspNetUsers"" WHERE ""NormalizedEmail"" = 'ADMIN@PINDAH.ORG'", conn))
        authorId = (string)(await a.ExecuteScalarAsync())!;

    var now = DateTime.UtcNow;
    await using var ins = new NpgsqlCommand(@"INSERT INTO pindah.""News"" (""Heading"",""Content"",""Slug"",""DateCreated"",""DateModified"",""CoverImageUrl"",""Status"",""IsFeatured"",""AuthorId"",""ScheduledAt"",""SocialText"")
        VALUES (@h,@c,@s,@now,@now,@cover,0,false,@author,@sched,@social) RETURNING ""Id""", conn);
    ins.Parameters.AddWithValue("h", heading);
    ins.Parameters.AddWithValue("c", content);
    ins.Parameters.AddWithValue("s", slug);
    ins.Parameters.AddWithValue("now", now);
    ins.Parameters.AddWithValue("cover", $"https://pindah.org/news/cover/{slug}.jpg");
    ins.Parameters.AddWithValue("author", authorId);
    ins.Parameters.AddWithValue("sched", hold ? DBNull.Value : scheduledUtc);
    ins.Parameters.AddWithValue("social", social);
    var id = await ins.ExecuteScalarAsync();
    Console.WriteLine(hold
        ? $"HELD AS DRAFT id={id} | awaiting approval in Pindah Post Monitor | {words} words | {slug}"
        : $"QUEUED id={id} | {Cat(scheduledUtc)} Harare | {words} words | {slug}");
    return 0;
}
