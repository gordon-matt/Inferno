using System.Transactions;
using Hangfire;
using Hangfire.PostgreSql;
using Hangfire.SqlServer;
using Hangfire.Storage.MySql;
using Hangfire.Storage.SQLite;
using Inferno.Tasks.Scheduling;
using Microsoft.Extensions.DependencyInjection;

namespace Inferno.Tasks.Infrastructure;

/// <summary>Adds Hangfire for an installed site.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Background jobs for an installed site. Hangfire stores them in the same database family as the site,
    /// so a web farm runs each job once. Call this only when a connection string exists; before installation there is no database to use.
    /// SQLite jobs go in their own file so job writes do not contend with the site database.
    /// <see cref="ScheduledTaskRunner"/> is registered as transient.
    /// </summary>
    /// <param name="services">The collection to add Hangfire to.</param>
    /// <param name="provider">Sqlite, SqlServer, Npgsql, or MySql. A blank value is SQL Server.</param>
    /// <param name="connectionString">The site connection string. SQLite uses <c>App_Data/hangfire.db</c> instead.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddInfernoHangfire(this IServiceCollection services, string provider, string connectionString)
    {
        services.AddHangfire(configuration =>
        {
            configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings();

            if (string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
            {
                Directory.CreateDirectory("App_Data");
                configuration.UseSQLiteStorage("App_Data/hangfire.db");
            }
            else if (string.Equals(provider, "Npgsql", StringComparison.OrdinalIgnoreCase))
            {
                configuration.UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connectionString));
            }
            else if (string.Equals(provider, "MySql", StringComparison.OrdinalIgnoreCase))
            {
                configuration.UseStorage(new MySqlStorage(connectionString, new MySqlStorageOptions
                {
                    TransactionIsolationLevel = IsolationLevel.ReadCommitted,
                    QueuePollInterval = TimeSpan.FromSeconds(15),
                    JobExpirationCheckInterval = TimeSpan.FromHours(1),
                    CountersAggregateInterval = TimeSpan.FromMinutes(5),
                    PrepareSchemaIfNecessary = true,
                    DashboardJobListLimit = 50000,
                    TransactionTimeout = TimeSpan.FromMinutes(1),
                    TablesPrefix = "Hangfire",
                }));
            }
            else
            {
                configuration.UseSqlServerStorage(connectionString, new SqlServerStorageOptions
                {
                    SchemaName = "HangFire",
                    PrepareSchemaIfNecessary = true,
                });
            }
        });

        services.AddHangfireServer();
        services.AddTransient<ScheduledTaskRunner>();
        return services;
    }
}
