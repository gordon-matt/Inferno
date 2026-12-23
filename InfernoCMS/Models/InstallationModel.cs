using System.ComponentModel.DataAnnotations;
using Inferno.Web.Infrastructure;
using Inferno.Web.Localization;
using Localize;

namespace InfernoCMS.Models;

/// <summary>The database, administrator, and sample-data choices posted by the installation form.</summary>
public class InstallationModel
{
    /// <summary>The email address of the first administrator.</summary>
    [Required]
    [EmailAddress]
    [LocalizedDisplayName(LocalizableStrings.Installation.AdminEmail)]
    public string AdminEmail { get; set; }

    /// <summary>The first administrator's password.</summary>
    [Required]
    [LocalizedStringLength(100, LocalizableStrings.Installation.PasswordLength, MinimumLength = 8)]
    [DataType(DataType.Password)]
    [LocalizedDisplayName(LocalizableStrings.Installation.AdminPassword)]
    public string AdminPassword { get; set; }

    /// <summary>The password typed a second time. It must match <see cref="AdminPassword"/>.</summary>
    [DataType(DataType.Password)]
    [LocalizedCompare("AdminPassword", LocalizableStrings.Installation.PasswordMismatch)]
    [LocalizedDisplayName(LocalizableStrings.Installation.ConfirmPassword)]
    public string ConfirmPassword { get; set; }

    /// <summary>One of <see cref="DatabaseProviders"/>. Defaults to SQL Server.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabaseProvider)]
    public string DatabaseProvider { get; set; } = DatabaseProviders.SqlServer;

    /// <summary>Whether the user typed a full connection string instead of the server fields.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.EnterConnectionString)]
    public bool EnterConnectionString { get; set; }

    /// <summary>The full connection string, used when <see cref="EnterConnectionString"/> is <see langword="true"/>.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.ConnectionString)]
    public string ConnectionString { get; set; }

    /// <summary>The database server address. Defaults to the local SQL Server.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabaseServer)]
    public string DatabaseServer { get; set; } = ".";

    /// <summary>The server port. Used by PostgreSQL and MySQL. Zero means the provider default.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabasePort)]
    public int DatabasePort { get; set; }

    /// <summary>
    /// Optional MySQL or MariaDB version. Blank uses the latest supported MySQL version.
    /// <c>mariadb</c> selects the latest supported MariaDB version.
    /// </summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabaseServerVersion)]
    public string DatabaseServerVersion { get; set; }

    /// <summary>The database name. Defaults to Inferno.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabaseName)]
    public string DatabaseName { get; set; } = "Inferno";

    /// <summary>The SQLite file path. Defaults to App_Data/Inferno.db.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabaseFile)]
    public string DatabaseFile { get; set; } = "App_Data/Inferno.db";

    /// <summary>Whether the connection uses integrated security. SQL Server only. Defaults to <see langword="true"/>.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.UseWindowsAuthentication)]
    public bool UseWindowsAuthentication { get; set; } = true;

    /// <summary>The database login, used when Windows authentication is off or the provider is not SQL Server.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabaseUsername)]
    public string DatabaseUsername { get; set; }

    /// <summary>The database login password.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabasePassword)]
    public string DatabasePassword { get; set; }

    /// <summary>Whether installation should create sample data.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.CreateSampleData)]
    public bool CreateSampleData { get; set; }

    /// <summary>The site's default language. Defaults to en-US.</summary>
    public string DefaultLanguage { get; set; } = "en-US";

    /// <summary>
    /// Builds the connection string for <see cref="DatabaseProvider"/> from the posted fields.
    /// </summary>
    /// <returns>
    /// The trimmed <see cref="ConnectionString"/> when <see cref="EnterConnectionString"/> is <see langword="true"/>.
    /// Otherwise a connection string for the chosen provider.
    /// </returns>
    public string BuildConnectionString()
    {
        if (EnterConnectionString)
        {
            return ConnectionString?.Trim();
        }

        return DatabaseProviders.Resolve(DatabaseProvider) switch
        {
            DatabaseProviders.Sqlite => $"Data Source={DatabaseFile?.Trim()};Foreign Keys=True",
            DatabaseProviders.Npgsql => BuildNpgsqlConnectionString(),
            DatabaseProviders.MySql => BuildMySqlConnectionString(),
            _ => BuildSqlServerConnectionString(),
        };
    }

    private string BuildSqlServerConnectionString()
    {
        if (UseWindowsAuthentication)
        {
            return $"Server={DatabaseServer};Initial Catalog={DatabaseName};Integrated Security=True;Persist Security Info=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
        }

        return $"Server={DatabaseServer};Initial Catalog={DatabaseName};User={DatabaseUsername};Password={DatabasePassword};Persist Security Info=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
    }

    private string BuildNpgsqlConnectionString()
    {
        int port = DatabasePort > 0 ? DatabasePort : 5432;
        return $"Host={DatabaseServer};Port={port};Database={DatabaseName};Username={DatabaseUsername};Password={DatabasePassword}";
    }

    private string BuildMySqlConnectionString()
    {
        int port = DatabasePort > 0 ? DatabasePort : 3306;
        // Hangfire's MySQL storage needs user variables on the same connection string.
        return $"Server={DatabaseServer};Port={port};Database={DatabaseName};User={DatabaseUsername};Password={DatabasePassword};Allow User Variables=True";
    }
}
