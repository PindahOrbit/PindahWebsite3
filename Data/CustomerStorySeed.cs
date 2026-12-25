using Microsoft.EntityFrameworkCore;
using PindahWebsite3.Models;

namespace PindahWebsite3.Data;

/// <summary>
/// First-run customer list plus one-off data migrations, applied once on startup and recorded in
/// pindah."DataMigrations" so later edits made in Admin &gt; Customers are never overwritten.
/// In Zimbabwe each pharmacy branch is a separate legal entity, so every branch is its own record.
/// </summary>
public static class CustomerStorySeed
{
    private const string LogoBase = "https://pindah.org/images/clients/";
    private const string BranchesMigration = "20261118-customer-branches-and-logos";
    private const string BrightTrinityMigration = "20261118-bright-logo-trinity-health-logistics";

    public const string CreateMigrationTableSql = """
        CREATE TABLE IF NOT EXISTS pindah."DataMigrations" (
            "Id" character varying(200) PRIMARY KEY,
            "AppliedAt" timestamp without time zone NOT NULL DEFAULT (now() AT TIME ZONE 'utc')
        );
        """;

    public static List<CustomerStory> Build() => new()
    {
        new() { Name = "Bright Distribution", Slug = "bright-distribution", Category = CustomerStoryCategories.Wholesale, IsHealth = true, Locations = "Head office warehouse", ModulesUsed = "Pindah ERP", Summary = CustomerStorySeedContent.BrightDistributionSummary, Story = CustomerStorySeedContent.BrightDistributionStory, LogoUrl = LogoBase + "bright-distribution.webp", IsPublished = true, SortOrder = 10 },
        new() { Name = "Long Range Pharmacy", Slug = "long-range-pharmacy-shawasha", Category = CustomerStoryCategories.Pharmacy, IsHealth = true, Locations = "Shawasha", ModulesUsed = "BasaRx", Summary = CustomerStorySeedContent.LongRangeSummary, Story = CustomerStorySeedContent.LongRangeStory("Shawasha", "Kelvin Corner"), LogoUrl = LogoBase + "long-range-pharmacy.jpg", IsPublished = true, SortOrder = 20 },
        new() { Name = "Long Range Pharmacy", Slug = "long-range-pharmacy-kelvin-corner", Category = CustomerStoryCategories.Pharmacy, IsHealth = true, Locations = "Kelvin Corner", ModulesUsed = "BasaRx", Summary = CustomerStorySeedContent.LongRangeSummary, Story = CustomerStorySeedContent.LongRangeStory("Kelvin Corner", "Shawasha"), LogoUrl = LogoBase + "long-range-pharmacy.jpg", IsPublished = true, SortOrder = 21 },
        new() { Name = "Bright Pharmacy", Slug = "bright-pharmacy-southerton", Category = CustomerStoryCategories.Pharmacy, IsHealth = true, Locations = "Southerton", ModulesUsed = "BasaRx", Summary = CustomerStorySeedContent.BrightPharmacySummary, Story = CustomerStorySeedContent.BrightPharmacyStory("Southerton", "Westgate"), LogoUrl = LogoBase + "bright-distribution.webp", IsPublished = true, SortOrder = 30 },
        new() { Name = "Bright Pharmacy", Slug = "bright-pharmacy-westgate", Category = CustomerStoryCategories.Pharmacy, IsHealth = true, Locations = "Westgate", ModulesUsed = "BasaRx", Summary = CustomerStorySeedContent.BrightPharmacySummary, Story = CustomerStorySeedContent.BrightPharmacyStory("Westgate", "Southerton"), LogoUrl = LogoBase + "bright-distribution.webp", IsPublished = true, SortOrder = 31 },
        // Trinity runs medicine delivery on the Pindah logistics module (not BasaRx), so it is labelled "Health logistics".
        new() { Name = "Trinity Pharmacy", Slug = "trinity-pharmacy", Category = CustomerStoryCategories.HealthLogistics, IsHealth = true, ModulesUsed = "Logistics", Summary = CustomerStorySeedContent.TrinitySummary, Story = CustomerStorySeedContent.TrinityStory, LogoUrl = LogoBase + "trinity-pharmacy.png", IsPublished = true, SortOrder = 40 },
        new() { Name = "University of Zimbabwe", Slug = "university-of-zimbabwe", Category = CustomerStoryCategories.Education, IsHealth = false, Locations = "Faculty of Agriculture", ModulesUsed = "Feed formulation", Summary = CustomerStorySeedContent.UniversityOfZimbabweSummary, Story = CustomerStorySeedContent.UniversityOfZimbabweStory, LogoUrl = LogoBase + "university-of-zimbabwe.png", IsPublished = true, SortOrder = 50 },
        new() { Name = "Zimbabwe Insurance Brokers", Slug = "zimbabwe-insurance-brokers", Category = CustomerStoryCategories.Insurance, IsHealth = false, ModulesUsed = "Server replication", Summary = CustomerStorySeedContent.ZibSummary, Story = CustomerStorySeedContent.ZibStory, IsPublished = true, SortOrder = 60 },
        new() { Name = "Transnational Auto", Slug = "transnational-auto", Category = CustomerStoryCategories.Automotive, IsHealth = false, ModulesUsed = "Pindah ERP", Summary = CustomerStorySeedContent.TransnationalAutoSummary, Story = CustomerStorySeedContent.TransnationalAutoStory, LogoUrl = LogoBase + "transnational-auto.webp", IsPublished = true, SortOrder = 70 },
    };

    public static async Task ApplyAsync(PindahWebsite3Context context)
    {
        await context.Database.ExecuteSqlRawAsync(CreateMigrationTableSql);

        if (await RunOnceAsync(context, BranchesMigration, () => BranchesAndLogosAsync(context)))
        {
            // Fresh installs are seeded with the final data, so later steps have nothing to change.
        }

        await RunOnceAsync(context, BrightTrinityMigration, async () =>
        {
            // Bright Pharmacy branches use the Bright group logo and go live.
            foreach (var c in await context.CustomerStories.Where(c => c.Slug.StartsWith("bright-pharmacy-")).ToListAsync())
            {
                if (string.IsNullOrEmpty(c.LogoUrl))
                {
                    c.LogoUrl = LogoBase + "bright-distribution.webp";
                }

                c.IsPublished = true;
            }

            // Trinity is shown on basarx.com, clearly labelled as health logistics (it does not use BasaRx).
            var trinity = await context.CustomerStories.FirstOrDefaultAsync(c => c.Slug == "trinity-pharmacy");
            if (trinity != null)
            {
                trinity.Category = CustomerStoryCategories.HealthLogistics;
                trinity.IsHealth = true;
            }
        });
    }

    private static async Task<bool> RunOnceAsync(PindahWebsite3Context context, string id, Func<Task> step)
    {
        var done = await context.Database
            .SqlQuery<int>($"SELECT COUNT(*)::int AS \"Value\" FROM pindah.\"DataMigrations\" WHERE \"Id\" = {id}")
            .SingleAsync() > 0;
        if (done)
        {
            return false;
        }

        await step();
        await context.SaveChangesAsync();
        await context.Database.ExecuteSqlAsync($"INSERT INTO pindah.\"DataMigrations\" (\"Id\") VALUES ({id}) ON CONFLICT DO NOTHING");
        return true;
    }

    private static async Task BranchesAndLogosAsync(PindahWebsite3Context context)
    {
        var seed = Build();

        if (!await context.CustomerStories.AnyAsync())
        {
            context.CustomerStories.AddRange(seed);
            return;
        }

        // Earlier versions listed each chain as one record. Replace those with one record per branch.
        var legacy = await context.CustomerStories
            .Where(c => c.Slug == "long-range-pharmacy" || c.Slug == "bright-pharmacy")
            .ToListAsync();
        context.CustomerStories.RemoveRange(legacy);

        var existing = (await context.CustomerStories.Select(c => c.Slug).ToListAsync()).ToHashSet();
        context.CustomerStories.AddRange(seed.Where(s => !existing.Contains(s.Slug)));

        foreach (var c in await context.CustomerStories.ToListAsync())
        {
            var wanted = seed.FirstOrDefault(s => s.Slug == c.Slug);
            if (wanted == null)
            {
                continue;
            }

            if (string.IsNullOrEmpty(c.LogoUrl))
            {
                c.LogoUrl = wanted.LogoUrl;
            }

            if (string.IsNullOrEmpty(c.Locations) && !string.IsNullOrEmpty(wanted.Locations))
            {
                c.Locations = wanted.Locations;
            }
        }
    }
}
