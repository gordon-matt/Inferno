using Extenso.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace InfernoCMS.Data.MySql;

/// <summary>Opens MySQL contexts. Migrations live in this assembly.</summary>
public class ApplicationDbContextFactory : IDbContextFactory
{
    /// <summary>The MySQL connection used when the caller does not pass one.</summary>
    public string ConnectionString { get; }

    /// <summary>Creates a factory for <paramref name="connectionString"/>.</summary>
    public ApplicationDbContextFactory(string connectionString)
    {
        ConnectionString = connectionString;
    }

    /// <inheritdoc />
    public DbContext GetContext() => new ApplicationDbContext(BuildOptions(ConnectionString));

    /// <inheritdoc />
    public DbContext GetContext(string connectionString) => new ApplicationDbContext(BuildOptions(connectionString));

    /// <summary>MySQL options that load migrations from this assembly.</summary>
    public static DbContextOptions<ApplicationDbContext> BuildOptions(string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        Configure(optionsBuilder, connectionString);
        return optionsBuilder.Options;
    }

    /// <summary>Configures <paramref name="optionsBuilder"/> for MySQL.</summary>
    public static void Configure(DbContextOptionsBuilder optionsBuilder, string connectionString) =>
        optionsBuilder.UseMySQL(connectionString, mySql =>
            mySql.MigrationsAssembly(typeof(ApplicationDbContextFactory).Assembly.GetName().Name));
}
