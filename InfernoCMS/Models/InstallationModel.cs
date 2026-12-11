using System.ComponentModel.DataAnnotations;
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

    /// <summary>Whether the user typed a full connection string instead of the server fields.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.EnterConnectionString)]
    public bool EnterConnectionString { get; set; }

    /// <summary>The full connection string, used when <see cref="EnterConnectionString"/> is <see langword="true"/>.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.ConnectionString)]
    public string ConnectionString { get; set; }

    /// <summary>The SQL Server address. Defaults to the local server.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabaseServer)]
    public string DatabaseServer { get; set; } = ".";

    /// <summary>The database name. Defaults to Inferno.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabaseName)]
    public string DatabaseName { get; set; } = "Inferno";

    /// <summary>Whether the connection uses integrated security. Defaults to <see langword="true"/>.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.UseWindowsAuthentication)]
    public bool UseWindowsAuthentication { get; set; } = true;

    /// <summary>The SQL login, used when <see cref="UseWindowsAuthentication"/> is <see langword="false"/>.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabaseUsername)]
    public string DatabaseUsername { get; set; }

    /// <summary>The SQL login password, used when <see cref="UseWindowsAuthentication"/> is <see langword="false"/>.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.DatabasePassword)]
    public string DatabasePassword { get; set; }

    /// <summary>Whether installation should create sample data.</summary>
    [LocalizedDisplayName(LocalizableStrings.Installation.CreateSampleData)]
    public bool CreateSampleData { get; set; }

    /// <summary>The site's default language. Defaults to en-US.</summary>
    public string DefaultLanguage { get; set; } = "en-US";

    /// <summary>
    /// Builds the SQL Server connection string from the posted fields.
    /// </summary>
    /// <returns>
    /// The trimmed <see cref="ConnectionString"/> when <see cref="EnterConnectionString"/> is <see langword="true"/>.
    /// Otherwise a connection string for <see cref="DatabaseServer"/> and <see cref="DatabaseName"/>, using integrated security or the SQL login.
    /// </returns>
    public string BuildConnectionString()
    {
        if (EnterConnectionString)
        {
            return ConnectionString?.Trim();
        }

        if (UseWindowsAuthentication)
        {
            return $"Server={DatabaseServer};Initial Catalog={DatabaseName};Integrated Security=True;Persist Security Info=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
        }

        return $"Server={DatabaseServer};Initial Catalog={DatabaseName};User={DatabaseUsername};Password={DatabasePassword};Persist Security Info=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
    }
}
