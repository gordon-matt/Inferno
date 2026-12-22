using Inferno.Web.Infrastructure;
using Inferno.Web.Security;
using Localize;
using Localize.Data.MySql;
using Localize.Data.Npgsql;
using Localize.Data.Sql;
using Localize.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace Inferno.Web.Localization;

/// <summary>Service registration for the shared localization catalog.</summary>
public static class CmsLocalizationExtensions
{
    /// <summary>
    /// Registers the shared localization catalog. Pass the site provider and connection string when the database
    /// is installed. Without a connection string, language packs still resolve and the admin stays unavailable.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="provider">One of <see cref="DatabaseProviders"/>. Ignored when <paramref name="connectionString"/> is blank.</param>
    /// <param name="connectionString">The site database. Whitespace skips the catalog store.</param>
    /// <returns>The same collection, so calls can be chained.</returns>
    public static IServiceCollection AddCmsLocalization(this IServiceCollection services, string provider, string connectionString)
    {
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            switch (DatabaseProviders.Resolve(provider))
            {
                case DatabaseProviders.Sqlite:
                    services.AddLocalizeSqlite(connectionString);
                    break;
                case DatabaseProviders.Npgsql:
                    services.AddLocalizeNpgsql(connectionString);
                    break;
                case DatabaseProviders.MySql:
                    services.AddLocalizeMySql(connectionString);
                    break;
                default:
                    services.AddLocalizeSqlServer(connectionString);
                    break;
            }
        }

        services.AddLocalize<TenantLocalizationScope>(options =>
        {
            options.TrackMissingKeys = true;
            options.ManagePolicy = InfernoWebPolicies.LanguagesWrite;
        });

        return services;
    }
}
