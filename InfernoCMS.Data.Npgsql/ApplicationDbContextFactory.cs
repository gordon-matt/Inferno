using Extenso.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace InfernoCMS.Data.Npgsql;

/// <summary>Opens PostgreSQL contexts. Migrations live in this assembly.</summary>
public class ApplicationDbContextFactory : IDbContextFactory
{
    /// <summary>The PostgreSQL connection used when the caller does not pass one.</summary>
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

    /// <summary>PostgreSQL options that load migrations from this assembly.</summary>
    public static DbContextOptions<ApplicationDbContext> BuildOptions(string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        Configure(optionsBuilder, connectionString);
        return optionsBuilder.Options;
    }

    /// <summary>Configures <paramref name="optionsBuilder"/> for PostgreSQL.</summary>
    public static void Configure(DbContextOptionsBuilder optionsBuilder, string connectionString) =>
        optionsBuilder.UseNpgsql(connectionString, npgsql =>
            npgsql.MigrationsAssembly(typeof(ApplicationDbContextFactory).Assembly.GetName().Name));
}
