using Extenso.Data.Entity;
using Inferno.Web.Infrastructure;
using InfernoCMS.Data;
using InfernoCMS.Data.MySql;
using InfernoCMS.Data.Npgsql;
using InfernoCMS.Data.Sql;
using InfernoCMS.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace InfernoCMS.Services;

/// <summary>
/// Opens an <see cref="ApplicationDbContext"/> from the saved data settings, or an in-memory database before installation.
/// </summary>
public class DataSettingsDbContextFactory : IDbContextFactory
{
    /// <inheritdoc />
    /// <remarks>
    /// Uses the provider and connection string saved by installation when a connection string exists.
    /// When that is missing, returns an in-memory database named InfernoCMS.
    /// </remarks>
    public DbContext GetContext()
    {
        var settings = DataSettingsManager.LoadSettings();
        if (!string.IsNullOrWhiteSpace(settings.ConnectionString))
        {
            return GetContext(settings.ProviderName, settings.ConnectionString, settings.MySqlServerVersion);
        }

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("InfernoCMS")
            .Options;
        return new ApplicationDbContext(options);
    }

    /// <inheritdoc />
    /// <remarks>Uses the provider saved by installation. A blank provider is SQL Server.</remarks>
    public DbContext GetContext(string connectionString)
    {
        var settings = DataSettingsManager.LoadSettings();
        return GetContext(settings.ProviderName, connectionString, settings.MySqlServerVersion);
    }

    private static DbContext GetContext(string provider, string connectionString, string mySqlServerVersion) =>
        DatabaseProviders.Resolve(provider) switch
        {
            DatabaseProviders.Sqlite => new InfernoCMS.Data.Sqlite.ApplicationDbContextFactory(connectionString).GetContext(),
            DatabaseProviders.Npgsql => new InfernoCMS.Data.Npgsql.ApplicationDbContextFactory(connectionString).GetContext(),
            DatabaseProviders.MySql => new InfernoCMS.Data.MySql.ApplicationDbContextFactory(connectionString, mySqlServerVersion).GetContext(),
            _ => new InfernoCMS.Data.Sql.ApplicationDbContextFactory(connectionString).GetContext(),
        };
}
