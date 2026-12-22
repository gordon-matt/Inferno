using Extenso.Data.Entity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace InfernoCMS.Data.Sqlite;

/// <summary>Opens SQLite contexts, turns foreign keys on, and creates the database folder when it is missing.</summary>
public class ApplicationDbContextFactory : IDbContextFactory
{
    /// <summary>The SQLite connection used when the caller does not pass one.</summary>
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

    /// <summary>SQLite options that load migrations from this assembly.</summary>
    public static DbContextOptions<ApplicationDbContext> BuildOptions(string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        Configure(optionsBuilder, connectionString);
        return optionsBuilder.Options;
    }

    /// <summary>Configures <paramref name="optionsBuilder"/> for SQLite.</summary>
    public static void Configure(DbContextOptionsBuilder optionsBuilder, string connectionString)
    {
        optionsBuilder.UseSqlite(Prepare(connectionString), sqlite =>
            sqlite.MigrationsAssembly(typeof(ApplicationDbContextFactory).Assembly.GetName().Name));
        // Inferno tables keep the inferno schema in the model. SQLite ignores schemas.
        optionsBuilder.ConfigureWarnings(warnings => warnings.Ignore(SqliteEventId.SchemaConfiguredWarning));
    }

    /// <summary>
    /// Creates the database folder, since SQLite creates a missing file but not a missing directory,
    /// and turns foreign keys on.
    /// </summary>
    public static string Prepare(string connectionString)
    {
        var builder = new SqliteConnectionStringBuilder(connectionString) { ForeignKeys = true };

        if (builder.DataSource is { Length: > 0 } dataSource
            && !dataSource.Equals(":memory:", StringComparison.OrdinalIgnoreCase)
            && builder.Mode != SqliteOpenMode.Memory
            && Path.GetDirectoryName(Path.GetFullPath(dataSource)) is { Length: > 0 } directory)
        {
            Directory.CreateDirectory(directory);
        }

        return builder.ToString();
    }
}
