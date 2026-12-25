using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace PindahWebsite3.Data;

/// <summary>
/// The site runs on Postgres only (Supabase in production). Accepts either an Npgsql string
/// ("Host=...;Database=...") or a URL ("postgresql://user:pass@host/db?sslmode=require").
/// </summary>
public static class DatabaseConfig
{
    public static bool IsPostgres(string? connectionString) =>
        !string.IsNullOrWhiteSpace(connectionString) &&
        (connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
         connectionString.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase) ||
         connectionString.Contains("Host=", StringComparison.OrdinalIgnoreCase));

    public static string ToNpgsql(string connectionString)
    {
        if (!connectionString.StartsWith("postgres", StringComparison.OrdinalIgnoreCase) ||
            !connectionString.Contains("://", StringComparison.Ordinal))
        {
            return connectionString;
        }

        var uri = new Uri(connectionString);
        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
            SslMode = SslMode.Require
        };

        foreach (var pair in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var kv = pair.Split('=', 2);
            if (kv[0].Equals("sslmode", StringComparison.OrdinalIgnoreCase) && kv.Length == 2 &&
                Enum.TryParse<SslMode>(kv[1], true, out var mode))
            {
                builder.SslMode = mode;
            }
        }

        return builder.ConnectionString;
    }

    public static void Configure(DbContextOptionsBuilder options, string connectionString)
    {
        if (!IsPostgres(connectionString))
        {
            throw new InvalidOperationException(
                "The database connection string must be a Postgres (Supabase) connection string. " +
                "Set ConnectionStrings:PindahWebsite3ContextConnection in appsettings.Secrets.json.");
        }

        // Accept DateTime values of any Kind (form input is often Unspecified).
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        options.UseNpgsql(ToNpgsql(connectionString), npgsql => npgsql.EnableRetryOnFailure(3));
    }

    /// <summary>
    /// Creates the site's tables on Postgres if they are missing. EnsureCreated cannot be used on Supabase because the
    /// database already contains Supabase's own system tables, so it would wrongly skip creating ours.
    /// </summary>
    public static async Task EnsurePostgresSchemaAsync(DbContext context, string schema = "pindah", string probeTable = "AspNetUsers")
    {
        var creator = context.GetService<IRelationalDatabaseCreator>();
        if (!await creator.ExistsAsync())
        {
            await creator.CreateAsync();
        }

        var present = await context.Database
            .SqlQuery<int>($"SELECT COUNT(*)::int AS \"Value\" FROM information_schema.tables WHERE table_schema = {schema} AND table_name = {probeTable}")
            .SingleAsync();
        if (present == 0)
        {
            await creator.CreateTablesAsync();
        }
    }
}
