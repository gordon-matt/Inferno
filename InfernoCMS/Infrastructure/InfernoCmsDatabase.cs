using Inferno.Web.Infrastructure;
using InfernoCMS.Data;
using Microsoft.EntityFrameworkCore;

namespace InfernoCMS.Infrastructure;

/// <summary>Opens the CMS database with the provider chosen at installation.</summary>
public static class InfernoCmsDatabase
{
    /// <summary>Registers <see cref="ApplicationDbContext"/> for <paramref name="provider"/>.</summary>
    public static IServiceCollection AddInfernoCmsDatabase(this IServiceCollection services, string provider, string connectionString, string? mySqlServerVersion = null)
    {
        services.AddDbContext<ApplicationDbContext>(options => Configure(options, provider, connectionString, mySqlServerVersion));
        return services;
    }

    /// <summary>Creates a context for installation, before the host has registered the installed provider.</summary>
    public static ApplicationDbContext CreateContext(string provider, string connectionString, string? mySqlServerVersion = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>();
        Configure(options, provider, connectionString, mySqlServerVersion);
        return new ApplicationDbContext(options.Options);
    }

    /// <summary>Applies the provider and points migrations at that provider's assembly.</summary>
    public static void Configure(DbContextOptionsBuilder options, string provider, string connectionString, string? mySqlServerVersion = null)
    {
        switch (DatabaseProviders.Resolve(provider))
        {
            case DatabaseProviders.Sqlite:
                InfernoCMS.Data.Sqlite.ApplicationDbContextFactory.Configure(options, connectionString);
                break;
            case DatabaseProviders.Npgsql:
                InfernoCMS.Data.Npgsql.ApplicationDbContextFactory.Configure(options, connectionString);
                break;
            case DatabaseProviders.MySql:
                InfernoCMS.Data.MySql.ApplicationDbContextFactory.Configure(options, connectionString, mySqlServerVersion);
                break;
            default:
                InfernoCMS.Data.Sql.ApplicationDbContextFactory.Configure(options, connectionString);
                break;
        }
    }

    /// <summary>A design-time connection for <paramref name="provider"/>.</summary>
    public static string DesignTimeConnectionString(string provider) => DatabaseProviders.Resolve(provider) switch
    {
        DatabaseProviders.Sqlite => "Data Source=inferno_design.db",
        DatabaseProviders.Npgsql => "Host=localhost;Database=Inferno;Username=postgres;Password=postgres",
        DatabaseProviders.MySql => "Server=localhost;Database=Inferno;User=root;Password=root;Allow User Variables=True",
        _ => "Server=.;Database=Inferno;Trusted_Connection=True;TrustServerCertificate=True",
    };
}
