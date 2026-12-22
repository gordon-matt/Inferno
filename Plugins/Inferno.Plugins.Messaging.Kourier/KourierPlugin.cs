using Inferno.Plugins.Kourier.Infrastructure;
using Inferno.Web.Areas.Admin;
using Inferno.Web.ContentManagement.Areas.Admin.Newsletters;
using Inferno.Web.Infrastructure;
using Inferno.Web.Navigation;
using Inferno.Web.Security.Permissions;
using InfernoCMS.Data.Entities;
using Kourier;
using Kourier.Core;
using Kourier.Data.MySql;
using Kourier.Data.Npgsql;
using Kourier.Data.Sql;
using Kourier.Data.Sqlite;
using Kourier.Identity;
using Kourier.PageKrafter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pluginz;
using Pluginz.Web;

namespace Inferno.Plugins.Kourier;

/// <summary>
/// Mounts Kourier at /admin/email and sends Inferno mail through it. Without this plugin Inferno keeps
/// its own SMTP settings, message templates and queued-mail task.
/// </summary>
public sealed class KourierPlugin : PluginBase, IWebPlugin
{
    /// <summary>The Pluginz system name. Inferno hides the built-in messaging menu while this plugin is active.</summary>
    public const string SystemName = "Inferno.Plugins.Messaging.Kourier";

    /// <inheritdoc />
    public override void ConfigureServices(IServiceCollection services, PluginContext context)
    {
        var installed = DataSettingsManager.LoadSettings();
        if (string.IsNullOrWhiteSpace(installed.ConnectionString))
        {
            return;
        }

        // Permission policies first. Kourier keeps a policy the host has already registered.
        services.Configure<AuthorizationOptions>(options => options.AddInfernoKourierPolicies());

        // Adapters first so AddKourier's TryAdd registrations do not win.
        services.AddScoped<IKourierTenantScope, InfernoKourierTenantScope>();
        services.AddScoped<IKourierSiteInfo, InfernoKourierSiteInfo>();
        services.AddKourier(options =>
        {
            options.BasePath = "/admin/email";
            options.PublicPath = "/email";
            options.Title = "Email";
            // Leave Area unset. Inferno stores one scheme for the whole site, and a pinned area would read a different key.
            options.MenuName = AdminMenuCatalog.MenuName;
            options.HomePath = "/admin";
        });

        switch (DatabaseProviders.Resolve(installed.ProviderName))
        {
            case DatabaseProviders.Sqlite:
                services.AddKourierSqlite(installed.ConnectionString);
                break;
            case DatabaseProviders.Npgsql:
                services.AddKourierNpgsql(installed.ConnectionString);
                break;
            case DatabaseProviders.MySql:
                services.AddKourierMySql(installed.ConnectionString);
                break;
            default:
                services.AddKourierSqlServer(installed.ConnectionString);
                break;
        }

        services.AddKourierPageKrafter(addPageKrafter: false);
        // Identity mail goes through Inferno templates and IEmailSender, which this plugin already replaces.
        services.AddKourierIdentity<ApplicationUser>(options => options.ReplaceEmailSender = false);
        services.Replace(ServiceDescriptor.Scoped<IKourierUserDirectory, InfernoKourierUserDirectory>());
        services.AddKourierTemplate<NewsletterEmailModel>(NewsletterEmailConsumer.SubscribedTemplate, definition =>
        {
            definition.DisplayName = "Newsletter subscribed";
            definition.Category = "Newsletters";
            definition.Description = "Sent when someone joins the newsletter.";
            definition.DefaultSubject = "Thank you for subscribing";
            definition.DefaultBody = "<p>Thank you, {{ user_name }}. You are signed up at {{ email }}.</p>";
            definition.IsSystem = true;
        });
        services.AddKourierTemplate<NewsletterEmailModel>(NewsletterEmailConsumer.UnsubscribedTemplate, definition =>
        {
            definition.DisplayName = "Newsletter unsubscribed";
            definition.Category = "Newsletters";
            definition.Description = "Sent when someone leaves the newsletter.";
            definition.DefaultSubject = "You have unsubscribed";
            definition.DefaultBody = "<p>{{ user_name }}, you have been removed from the mailing list.</p>";
            definition.IsSystem = true;
        });
        services.AddHostedService<KourierMessagingImporter>();
        services.AddSingleton<IPermissionProvider, KourierPermissionProvider>();
        services.AddSingleton<INavigationProvider, KourierNavigationProvider>();
        Inferno.Web.Localization.LanguagePackRegistration.Register(services, typeof(KourierPlugin).Assembly);
    }

    /// <inheritdoc />
    public void Configure(IApplicationBuilder app, PluginRuntimeContext context)
    {
        app.Use(async (http, next) =>
        {
            if (http.Request.Path.StartsWithSegments("/admin/messaging"))
            {
                string target = http.Request.Path.StartsWithSegments("/admin/messaging/queued-emails")
                    ? "/admin/email/queue"
                    : "/admin/email/templates";
                http.Response.Redirect(target);
                return;
            }

            await next();
        });
    }

    /// <inheritdoc />
    public void MapEndpoints(IEndpointRouteBuilder endpoints, PluginRuntimeContext context)
    {
        var installed = DataSettingsManager.LoadSettings();
        if (string.IsNullOrWhiteSpace(installed.ConnectionString))
        {
            return;
        }

        endpoints.MapKourier();
    }
}
