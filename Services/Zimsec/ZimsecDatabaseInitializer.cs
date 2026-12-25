using PindahWebsite3.Data;

namespace PindahWebsite3.Services.Zimsec;

public static class ZimsecDatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ZimsecContext>();
        await DatabaseConfig.EnsurePostgresSchemaAsync(context, "zimsec", "Students");
    }

    public static async Task SyncLibraryAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ZimsecLibraryIndexer>>();
        var indexer = scope.ServiceProvider.GetRequiredService<IZimsecLibraryIndexer>();
        try
        {
            var report = await indexer.SyncAsync();
            logger.LogInformation(
                "Zimsec library indexed: +{Added} ~{Updated} -{Removed} total={Total} failed={Failed}",
                report.Added, report.Updated, report.Removed, report.Total, report.Failed);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Zimsec library indexing failed");
        }
    }

}
