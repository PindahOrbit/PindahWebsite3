using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PindahWebsite3.Services.Zimsec;

/// <summary>
/// Private Supabase Storage bucket holding the ZIMSEC PDFs, so the library survives a hosting change.
/// The app keeps serving PDFs from disk; when a file is missing locally it is pulled from the bucket once and cached.
/// Config: Supabase:Url, Supabase:ServiceKey (secret, server-side only), Supabase:Bucket (default "zimsec").
/// </summary>
public class ZimsecCloudStore
{
    private readonly HttpClient _http;
    private readonly ILogger<ZimsecCloudStore> _logger;
    private readonly string? _url;
    private readonly string? _key;
    private readonly string _bucket;

    public ZimsecCloudStore(HttpClient http, IConfiguration configuration, ILogger<ZimsecCloudStore> logger)
    {
        _http = http;
        _logger = logger;
        _url = configuration["Supabase:Url"]?.TrimEnd('/');
        _key = configuration["Supabase:ServiceKey"];
        _bucket = configuration["Supabase:Bucket"] ?? "zimsec";
        _http.Timeout = TimeSpan.FromMinutes(5);
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_url) && !string.IsNullOrWhiteSpace(_key);

    private string ObjectUrl(string relativePath) =>
        $"{_url}/storage/v1/object/{_bucket}/{string.Join('/', relativePath.Replace('\\', '/').Split('/').Select(Uri.EscapeDataString))}";

    private HttpRequestMessage Request(HttpMethod method, string url)
    {
        var req = new HttpRequestMessage(method, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _key);
        req.Headers.Add("apikey", _key);
        return req;
    }

    /// <summary>Downloads relativePath to destination if it exists in the bucket.</summary>
    public async Task<bool> TryDownloadAsync(string relativePath, string destinationPath, CancellationToken ct = default)
    {
        if (!IsConfigured) return false;
        try
        {
            using var response = await _http.SendAsync(Request(HttpMethod.Get, ObjectUrl(relativePath)), HttpCompletionOption.ResponseHeadersRead, ct);
            if (!response.IsSuccessStatusCode) return false;

            Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
            var temp = destinationPath + ".part";
            await using (var file = File.Create(temp))
            {
                await response.Content.CopyToAsync(file, ct);
            }

            File.Move(temp, destinationPath, overwrite: true);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not fetch {Path} from cloud storage", relativePath);
            return false;
        }
    }

    public async Task EnsureBucketAsync(CancellationToken ct = default)
    {
        var req = Request(HttpMethod.Post, $"{_url}/storage/v1/bucket");
        req.Content = new StringContent(JsonSerializer.Serialize(new { id = _bucket, name = _bucket, @public = false, file_size_limit = 52428800 }), Encoding.UTF8, "application/json");
        using var response = await _http.SendAsync(req, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode && !body.Contains("already exists", StringComparison.OrdinalIgnoreCase) && !body.Contains("Duplicate", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Could not create bucket '{_bucket}': {(int)response.StatusCode} {body}");
        }
    }

    public async Task<bool> UploadAsync(string relativePath, string localPath, CancellationToken ct = default)
    {
        await using var stream = File.OpenRead(localPath);
        var req = Request(HttpMethod.Post, ObjectUrl(relativePath));
        req.Headers.Add("x-upsert", "true");
        req.Content = new StreamContent(stream);
        req.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        using var response = await _http.SendAsync(req, ct);
        if (response.IsSuccessStatusCode) return true;
        _logger.LogWarning("Upload failed for {Path}: {Status} {Body}", relativePath, (int)response.StatusCode, await response.Content.ReadAsStringAsync(ct));
        return false;
    }

    /// <summary>One-off: dotnet PindahWebsite3.dll --upload-zimsec  (uploads every PDF under wwwroot/zimsec).</summary>
    public async Task<int> UploadAllAsync(string libraryRoot)
    {
        if (!IsConfigured)
        {
            Console.Error.WriteLine("Set Supabase:Url and Supabase:ServiceKey (secret key) in appsettings.Secrets.json first.");
            return 1;
        }

        await EnsureBucketAsync();
        var files = Directory.EnumerateFiles(libraryRoot, "*.pdf", SearchOption.AllDirectories).ToList();
        Console.WriteLine($"Uploading {files.Count} PDFs to bucket '{_bucket}'...");
        var done = 0;
        var failed = 0;
        await Parallel.ForEachAsync(files, new ParallelOptions { MaxDegreeOfParallelism = 4 }, async (file, ct) =>
        {
            var rel = Path.GetRelativePath(libraryRoot, file).Replace('\\', '/');
            var ok = await UploadAsync(rel, file, ct);
            var n = ok ? Interlocked.Increment(ref done) : Interlocked.Increment(ref failed);
            if ((done + failed) % 50 == 0) Console.WriteLine($"  {done + failed}/{files.Count}");
        });
        Console.WriteLine($"Uploaded {done}, failed {failed}.");
        return failed == 0 ? 0 : 2;
    }
}
