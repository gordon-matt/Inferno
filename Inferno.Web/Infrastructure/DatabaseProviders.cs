namespace Inferno.Web.Infrastructure;

/// <summary>
/// Provider names stored in <see cref="DataSettings.ProviderName"/> and chosen on the installation page.
/// The values match the other apps: Sqlite, SqlServer, Npgsql, and MySql.
/// </summary>
public static class DatabaseProviders
{
    /// <summary>SQL Server. The value is <c>SqlServer</c>.</summary>
    public const string SqlServer = "SqlServer";

    /// <summary>SQLite. The value is <c>Sqlite</c>.</summary>
    public const string Sqlite = "Sqlite";

    /// <summary>PostgreSQL through Npgsql. The value is <c>Npgsql</c>.</summary>
    public const string Npgsql = "Npgsql";

    /// <summary>MySQL. The value is <c>MySql</c>.</summary>
    public const string MySql = "MySql";

    /// <summary>Every provider the installation page can choose.</summary>
    public static readonly string[] All = [SqlServer, Sqlite, Npgsql, MySql];

    /// <summary>
    /// Returns <paramref name="provider"/> when it is one of <see cref="All"/>.
    /// A blank value is SQL Server, so an older settings file that only stored a connection string still opens.
    /// </summary>
    /// <param name="provider">The stored or posted provider name.</param>
    /// <returns>A known provider name.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="provider"/> is not a known name.</exception>
    public static string Resolve(string provider)
    {
        if (string.IsNullOrWhiteSpace(provider))
        {
            return SqlServer;
        }

        foreach (string known in All)
        {
            if (string.Equals(known, provider, StringComparison.OrdinalIgnoreCase))
            {
                return known;
            }
        }

        throw new InvalidOperationException($"Unknown database provider '{provider}'. Expected SqlServer, Sqlite, Npgsql or MySql.");
    }

    /// <summary>Whether <paramref name="provider"/> is <see cref="Sqlite"/>.</summary>
    public static bool IsSqlite(string provider) =>
        string.Equals(Resolve(provider), Sqlite, StringComparison.Ordinal);

    /// <summary>Whether <paramref name="provider"/> stores Localize tables with the <c>Localize_</c> prefix instead of the localize schema.</summary>
    public static bool UsesPrefixedLocalizeTables(string provider)
    {
        string resolved = Resolve(provider);
        return resolved is Sqlite or MySql;
    }
}
