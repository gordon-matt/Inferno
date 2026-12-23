using Extenso.Data.Entity;
using Heroicsoft.NetForge.Data.MySql;
using Microsoft.EntityFrameworkCore;

namespace InfernoCMS.Data.MySql;

/// <summary>Opens MySQL contexts. Migrations live in this assembly.</summary>
public class ApplicationDbContextFactory : IDbContextFactory
{
    private readonly string? serverVersion;

    /// <summary>The MySQL connection used when the caller does not pass one.</summary>
    public string ConnectionString { get; }

    /// <summary>Creates a factory for <paramref name="connectionString"/>.</summary>
    public ApplicationDbContextFactory(string connectionString, string? serverVersion = null)
    {
        ConnectionString = connectionString;
        this.serverVersion = serverVersion;
    }

    /// <inheritdoc />
    public DbContext GetContext() => new ApplicationDbContext(BuildOptions(ConnectionString, serverVersion));

    /// <inheritdoc />
    public DbContext GetContext(string connectionString) => new ApplicationDbContext(BuildOptions(connectionString, serverVersion));

    /// <summary>MySQL options that load migrations from this assembly.</summary>
    public static DbContextOptions<ApplicationDbContext> BuildOptions(string connectionString, string? serverVersion = null)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        Configure(optionsBuilder, connectionString, serverVersion);
        return optionsBuilder.Options;
    }

    /// <summary>Configures <paramref name="optionsBuilder"/> for MySQL.</summary>
    public static void Configure(DbContextOptionsBuilder optionsBuilder, string connectionString, string? serverVersion = null) =>
        optionsBuilder.UseMySql(connectionString, MySqlServerVersions.Resolve(serverVersion), mySql =>
            mySql.MigrationsAssembly(typeof(ApplicationDbContextFactory).Assembly.GetName().Name));
}
