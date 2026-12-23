using Inferno.Web;
using Inferno.Web.Infrastructure;
using InfernoCMS.Infrastructure;
using InfernoCMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InfernoCMS.Controllers;

/// <summary>Collects a database provider and connection, migrates the database, and saves the first administrator.</summary>
public class InstallationController : Controller
{
    private readonly IWebHelper webHelper;

    /// <summary>Creates the controller with <paramref name="webHelper"/>.</summary>
    /// <param name="webHelper">Restarts the application after installation is saved.</param>
    public InstallationController(IWebHelper webHelper)
    {
        this.webHelper = webHelper;
    }

    /// <summary>Shows the installation form, or sends the browser home when a connection string is already saved.</summary>
    /// <returns>The installation form, or a redirect to the site root.</returns>
    [HttpGet("/installation")]
    public IActionResult Index()
    {
        if (IsInstalled())
        {
            return Redirect("/");
        }

        return View(new InstallationModel());
    }

    /// <summary>
    /// Validates the form, migrates the database, saves the data settings, and seeds a default tenant when none exists.
    /// The application restarts after the response completes.
    /// </summary>
    /// <param name="model">The posted installation choices.</param>
    /// <returns>
    /// A redirect to the site root when installation is already complete.
    /// The form again when validation fails or migration throws.
    /// Otherwise the completion view.
    /// </returns>
    [HttpPost("/installation")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(InstallationModel model)
    {
        if (IsInstalled())
        {
            return Redirect("/");
        }

        string provider;
        try
        {
            provider = DatabaseProviders.Resolve(model.DatabaseProvider);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.DatabaseProvider), ex.Message);
            return View(model);
        }

        model.DatabaseProvider = provider;

        if (model.EnterConnectionString)
        {
            if (string.IsNullOrWhiteSpace(model.ConnectionString))
            {
                ModelState.AddModelError(nameof(model.ConnectionString), "A connection string is required.");
            }
        }
        else if (provider == DatabaseProviders.Sqlite)
        {
            if (string.IsNullOrWhiteSpace(model.DatabaseFile))
            {
                ModelState.AddModelError(nameof(model.DatabaseFile), "The database file is required.");
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(model.DatabaseServer))
            {
                ModelState.AddModelError(nameof(model.DatabaseServer), "The database server is required.");
            }

            if (string.IsNullOrWhiteSpace(model.DatabaseName))
            {
                ModelState.AddModelError(nameof(model.DatabaseName), "The database name is required.");
            }

            bool needsLogin = provider != DatabaseProviders.SqlServer || !model.UseWindowsAuthentication;
            if (needsLogin && string.IsNullOrWhiteSpace(model.DatabaseUsername))
            {
                ModelState.AddModelError(nameof(model.DatabaseUsername), "The database username is required.");
            }
        }

        if (string.IsNullOrWhiteSpace(model.AdminEmail) || !model.AdminEmail.Contains('@'))
        {
            ModelState.AddModelError(nameof(model.AdminEmail), "Enter the administrator email address.");
        }

        if (string.IsNullOrWhiteSpace(model.AdminPassword) || !IsStrongPassword(model.AdminPassword))
        {
            ModelState.AddModelError(nameof(model.AdminPassword), "The password must be at least 8 characters and include an uppercase letter, a lowercase letter and a number.");
        }

        if (!string.Equals(model.AdminPassword, model.ConfirmPassword, StringComparison.Ordinal))
        {
            ModelState.AddModelError(nameof(model.ConfirmPassword), "The passwords do not match.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string connectionString = model.BuildConnectionString();

        try
        {
            await using var context = InfernoCmsDatabase.CreateContext(provider, connectionString, model.DatabaseServerVersion);
            await context.Database.MigrateAsync();

            var settings = new DataSettings
            {
                ProviderName = provider,
                ConnectionString = connectionString,
                MySqlServerVersion = provider == DatabaseProviders.MySql ? model.DatabaseServerVersion?.Trim() : null,
                AdminEmail = model.AdminEmail,
                AdminPassword = model.AdminPassword,
                DefaultLanguage = string.IsNullOrWhiteSpace(model.DefaultLanguage) ? "en-US" : model.DefaultLanguage,
                CreateSampleData = model.CreateSampleData
            };
            DataSettingsManager.SaveSettings(settings);
            DataSettingsHelper.ResetCache();

            if (!context.Tenants.Any())
            {
                context.Seed();
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
            return View(model);
        }

        Response.OnCompleted(() =>
        {
            webHelper.RestartAppDomain();
            return Task.CompletedTask;
        });

        return View("Complete");
    }

    private static bool IsStrongPassword(string password) =>
        !string.IsNullOrWhiteSpace(password)
        && password.Length >= 8
        && password.Any(char.IsUpper)
        && password.Any(char.IsLower)
        && password.Any(char.IsDigit);

    private bool IsInstalled()
    {
        var settings = DataSettingsManager.LoadSettings();
        return !string.IsNullOrWhiteSpace(settings.ConnectionString);
    }
}
