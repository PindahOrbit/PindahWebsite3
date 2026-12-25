using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PindahWebsite3.Data;
using PindahWebsite3.Areas.Identity.Data;
using PindahWebsite3.Jobs;
using PindahWebsite3.Routing;
using PindahWebsite3.Services.Zimsec;
using Quartz;
var builder = WebApplication.CreateBuilder(args);

// Secrets (Ollama API key, admin seed password) live outside source control:
// appsettings.Secrets.json (gitignored, kept beside the app on the server) or environment
// variables such as Ollama__ApiKey / Admin__Password. Environment variables win.
builder.Configuration.AddJsonFile("appsettings.Secrets.json", optional: true, reloadOnChange: true);
builder.Configuration.AddEnvironmentVariables();
var connectionString = builder.Configuration.GetConnectionString("PindahWebsite3ContextConnection") ?? throw new InvalidOperationException("Connection string 'PindahWebsite3ContextConnection' not found.");;

builder.Services.AddDbContext<PindahWebsite3Context>(options => DatabaseConfig.Configure(options, connectionString));

// ZIMSEC tables live in their own "zimsec" schema, so by default they share the main Supabase database.
var zimsecConnection = builder.Configuration.GetConnectionString("ZimsecContextConnection") ?? connectionString;
builder.Services.AddDbContext<ZimsecContext>(options => DatabaseConfig.Configure(options, zimsecConnection));
builder.Services.AddHttpClient<PindahWebsite3.Services.Zimsec.ZimsecCloudStore>();

builder.Services.AddScoped<IZimsecCatalogService, ZimsecCatalogService>();
builder.Services.AddScoped<IZimsecSearchService, ZimsecSearchService>();
builder.Services.AddScoped<IZimsecLibraryIndexer, ZimsecLibraryIndexer>();
builder.Services.AddScoped<ZimsecAuthService>();

builder.Services.AddDefaultIdentity<PindahWebsite3User>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<PindahWebsite3Context>();

builder.Services.AddAuthentication()
    .AddCookie(ZimsecAuthDefaults.Scheme, options =>
    {
        options.Cookie.Name = ZimsecAuthDefaults.CookieName;
        options.LoginPath = "/Zimsec";
        options.AccessDeniedPath = "/Zimsec";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
    });

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Configure max request limits for large bulk uploads
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 209715200; // 200 MB
});
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 209715200; // 200 MB
});

// SEO: URL routing optimization
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
    options.AppendTrailingSlash = false;
});

// SEO: Response compression for Core Web Vitals (skipped in Development so browser refresh / hot reload can inject HTML)
if (!builder.Environment.IsDevelopment())
{
    builder.Services.AddResponseCompression(options =>
    {
        options.EnableForHttps = true;
    });
}
builder.Services.AddResponseCaching();

// SEO: http -> https is a permanent move, so tell crawlers with 301 instead of the default 307.
builder.Services.AddHttpsRedirection(options => options.RedirectStatusCode = StatusCodes.Status301MovedPermanently);

builder.Services.AddHttpClient<PindahWebsite3.Services.OllamaChatService>();
builder.Services.AddScoped<PindahWebsite3.Services.SalesAgentService>();
builder.Services.AddScoped<PindahWebsite3.Services.FeaturedNewsService>();
builder.Services.Configure<PindahWebsite3.Services.ProductGuidesOptions>(
    builder.Configuration.GetSection(PindahWebsite3.Services.ProductGuidesOptions.SectionName));
builder.Services.AddSingleton<PindahWebsite3.Services.ProductGuideService>();
builder.Services.AddSingleton<PindahWebsite3.Services.ProductGuideSyncService>();
builder.Services.AddHostedService<PindahWebsite3.Services.ProductGuideSyncHostedService>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});


// Quartz: Scheduled news generation (runs daily at 02:00 UTC)
var newsGenerationEnabled = builder.Configuration.GetValue("NewsGeneration:Enabled", true);
builder.Services.AddHttpClient<PindahWebsite3.Services.SocialNotifier>();
builder.Services.AddTransient<PindahWebsite3.Services.PostEmailNotifier>();
builder.Services.AddQuartz(q =>
{
    var publishKey = new JobKey("ScheduledPublishJob");
    q.AddJob<ScheduledPublishJob>(publishKey);
    q.AddTrigger(opts => opts
        .ForJob(publishKey)
        .WithIdentity("ScheduledPublishJob-trigger")
        .WithCronSchedule("0 0/2 * * * ?")); // every 2 minutes: publish queued posts that are due

    // Second Instagram post of the day: customer spotlight at 15:00 UTC = 17:00 Harare.
    var spotlightKey = new JobKey("CustomerSpotlightJob");
    q.AddJob<CustomerSpotlightJob>(spotlightKey);
    q.AddTrigger(opts => opts
        .ForJob(spotlightKey)
        .WithIdentity("CustomerSpotlightJob-trigger")
        .WithCronSchedule("0 0 15 * * ?"));

    if (!newsGenerationEnabled)
    {
        return; // editors publish manually; set NewsGeneration:Enabled=true to resume AI drafts every 4 hours
    }

    var jobKey = new JobKey("NewsGenerationJob");
    q.AddJob<NewsGenerationJob>(jobKey);
    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("NewsGenerationJob-trigger")
        .WithCronSchedule("0 0 */4 * * ?")
        // Runs every 4 hours: 00:00, 04:00, 08:00, 12:00, 16:00, 20:00 UTC
    );
});
builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
builder.Services.AddHostedService<ZimsecLibrarySyncHostedService>();

var app = builder.Build();
PindahWebsite3.Services.SocialCardRenderer.PhotoRoot = app.Environment.WebRootPath ?? string.Empty;

// One-off: upload the ZIMSEC PDFs to private cloud storage:  dotnet PindahWebsite3.dll --upload-zimsec
var uploadIndex = Array.IndexOf(args, "--upload-zimsec");
if (uploadIndex >= 0)
{
    // Optional folder argument: dotnet PindahWebsite3.dll --upload-zimsec "D:\\path\\to\\wwwroot\\zimsec"
    var store = app.Services.GetRequiredService<PindahWebsite3.Services.Zimsec.ZimsecCloudStore>();
    var catalogRoot = uploadIndex + 1 < args.Length ? args[uploadIndex + 1] : Path.Combine(app.Environment.WebRootPath, "zimsec");
    return await store.UploadAllAsync(catalogRoot);
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<PindahWebsite3Context>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<PindahWebsite3User>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    PindahWebsite3.Data.DbSeeder.SeedAsync(context, userManager, roleManager, configuration).Wait();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseDeveloperExceptionPage();

// SEO: one indexed URL per page. www goes to the apex host, and the legacy /home/privacy and /home/sop
// paths go to /privacy and /sop, all with 301 so search engines merge them.
app.Use(async (context, next) =>
{
    var request = context.Request;
    if (HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method))
    {
        var host = request.Host.Host;
        if (host.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
        {
            var apex = host[4..] + (request.Host.Port.HasValue ? ":" + request.Host.Port : "");
            context.Response.Redirect($"https://{apex}{request.PathBase}{request.Path}{request.QueryString}", permanent: true);
            return;
        }

        var path = request.Path.Value ?? string.Empty;
        string? target = path.TrimEnd('/').ToLowerInvariant() switch
        {
            "/home/privacy" => "/privacy",
            "/home/sop" => "/sop",
            _ => null
        };
        if (target != null)
        {
            context.Response.Redirect(target + request.QueryString, permanent: true);
            return;
        }
    }

    await next();
});

app.UseHttpsRedirection();
if (!app.Environment.IsDevelopment())
{
    app.UseResponseCompression();
}
app.UseResponseCaching();
app.UseRouting();

app.Use(async (context, next) =>
{
    // Block direct PDF folder access only (o-level/a-level paths), not /zimsec controller routes.
    if (context.Request.Path.StartsWithSegments("/zimsec", out var remainder) &&
        (remainder.StartsWithSegments("/o-level") || remainder.StartsWithSegments("/a-level")))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }
    await next();
});

app.UseAuthentication();
app.UseAuthorization();
app.UseDeveloperExceptionPage();

var staticFileContentTypes = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
staticFileContentTypes.Mappings[".bak"] = "application/octet-stream";
app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = staticFileContentTypes
});

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "sop",
    pattern: "sop",
    defaults: new { controller = "Sop", action = "Index" });

app.MapControllerRoute(
    name: "seo-landing",
    pattern: "{slug}",
    defaults: new { controller = "Seo", action = "Landing" },
    constraints: new { slug = new SeoSlugRouteConstraint() });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();


app.Run();
return 0;
