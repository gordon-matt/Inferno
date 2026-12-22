using BlogKrafter;
using BlogKrafter.Data.MySql;
using BlogKrafter.Data.Npgsql;
using BlogKrafter.Data.Sql;
using BlogKrafter.Data.Sqlite;
using BlogKrafter.Tenancy;
using Dependo;
using Dependo.Autofac;
using GridKrafter;
using Hangfire;
using Heroicsoft.NetForge.Abstractions.Auth;
using Heroicsoft.NetForge.Abstractions.Navigation;
using Heroicsoft.NetForge.Components;
using Heroicsoft.NetForge.Components.Layout;
using Heroicsoft.NetForge.Components.Navigation;
using IdentityNexus;
using Inferno.Identity;
using Inferno.Security;
using Inferno.Tasks.Infrastructure;
using Inferno.Tasks.Scheduling;
using Inferno.Tenants;
using Inferno.Tenants.Entities;
using Inferno.Web.Areas.Admin;
using Inferno.Web.Areas.Admin.Home.Shared;
using Inferno.Web.Components;
using Inferno.Web.ContentManagement.Areas.Admin.Newsletters;
using Inferno.Web.ContentManagement.Areas.Admin.Pages;
using Inferno.Web.ContentManagement.Components;
using Inferno.Web.ContentManagement.Security;
using Inferno.Web.Infrastructure;
using Inferno.Web.Localization;
using Inferno.Web.Plugins;
using Inferno.Web.Scheduling;
using Inferno.Web.Security;
using Inferno.Web.Tenants;
using InfernoCMS.Areas.Identity;
using InfernoCMS.Data.Entities;
using InfernoCMS.Identity.Infrastructure;
using InfernoCMS.Identity.Permissions;
using InfernoCMS.Infrastructure;
using InfernoCMS.Infrastructure.Kourier;
using InfernoCMS.Shared;
using Kameleon;
using Kameleon.Components;
using Kameleon.Data.MySql;
using Kameleon.Data.Npgsql;
using Kameleon.Data.Sql;
using Kameleon.Data.Sqlite;
using Kameleon.Tenancy;
using Kourier;
using Kourier.Core;
using Kourier.Data.MySql;
using Kourier.Data.Npgsql;
using Kourier.Data.Sql;
using Kourier.Data.Sqlite;
using Kourier.Identity;
using Kourier.PageKrafter;
using Localize.Admin;
using Localize.Admin.Pages;
using LogVue;
using LogVue.Data.MySql;
using LogVue.Data.Npgsql;
using LogVue.Data.Sql;
using LogVue.Data.Sqlite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OfficeOpenXml;
using PageKrafter;
using PageKrafter.Components;
using PageKrafter.Files;
using Pickstack;
using Pickstack.FileManager.WebFilez;
using Pickstack.RichTextEditor.TinyMce8;
using Pluginz;
using Pluginz.Components;
using Pluginz.Components.Pages;
using Pluginz.Web;
using WebFilez.Plugins.Video;

ExcelPackage.License.SetNonCommercialOrganization("Inferno");

// Plugins are loaded by Pluginz before the container is built, so Dependo does not also
// load every DLL in the output folder while discovering registrars and startup types.
DependoCatalog.ProbeBinFolder = false;

// Third-party assemblies in the output folder. Microsoft, System, Autofac, EPPlus, Newtonsoft,
// and Serilog are already skipped. Inferno, its plugins, and the application libraries stay included.
DependoCatalog.SkipAssembliesStartingWith(
    "AngleSharp",
    "Ardalis",
    "dotnet-aspnet-codegenerator",
    "Fluid",
    "Hangfire",
    "HtmlSanitizer",
    "Humanizer",
    "Kourier",
    "LinqKit",
    "MailKit",
    "Markdig",
    "MimeKit",
    "Mono.TextTemplating",
    "NuGet",
    "Parlot",
    "SharpCompress",
    "SkiaSharp",
    "TimeZoneConverter",
    "Xabe");

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseServiceProviderFactory(new DependoAutofacServiceProviderFactory());

#region Services

var services = builder.Services;
var configuration = builder.Configuration;

// Installed means the installation page has saved a connection. Until then there is no database.
var installedSettings = DataSettingsManager.LoadSettings();
bool databaseInstalled = !string.IsNullOrWhiteSpace(installedSettings.ConnectionString);
string connectionString = databaseInstalled ? installedSettings.ConnectionString : null;
// Installation stores the provider. Design-time tools ignore that file and use INFERNO_EF_PROVIDER, or SQL Server.
string databaseProvider = EF.IsDesignTime
    ? DatabaseProviders.Resolve(Environment.GetEnvironmentVariable("INFERNO_EF_PROVIDER"))
    : DatabaseProviders.Resolve(installedSettings.ProviderName);

if (databaseInstalled || EF.IsDesignTime)
{
    // The migration tools need a model even before installation has saved a connection.
    services.AddInfernoCmsDatabase(
        databaseProvider,
        EF.IsDesignTime || string.IsNullOrWhiteSpace(connectionString)
            ? InfernoCmsDatabase.DesignTimeConnectionString(databaseProvider)
            : connectionString);
}
else
{
    services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase("InfernoCMS"));
}

#region Account / Identity

services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

services.AddInfernoIdentity().AddDefaultUI();
services.AddSingleton<IAuthProviderService>(new AuthProviderService(AuthProvider.Identity, null));
services.AddNetForgeComponents(ui => ui.ThemeStorageKey = "inferno.theme");
//services.AddNetForgeToolbarItem<LanguageMenu>();
services.AddLogVue(options => options.Title = "Inferno CMS");
// The connection string comes from installation. Until then LogVue starts without a store.
if (!string.IsNullOrWhiteSpace(connectionString))
{
    switch (databaseProvider)
    {
        case DatabaseProviders.Sqlite:
            services.AddLogVueSqlite(connectionString);
            break;
        case DatabaseProviders.Npgsql:
            services.AddLogVueNpgsql(connectionString);
            break;
        case DatabaseProviders.MySql:
            services.AddLogVueMySql(connectionString);
            break;
        default:
            services.AddLogVueSqlServer(connectionString);
            break;
    }
}
services.Configure<ForgeShellOptions>(shell =>
{
    shell.Brand = "Inferno CMS";
    shell.BrandHref = "/admin";
    // Logo_Dark is the dark artwork for the light theme. Logo_Light is the pale artwork for the dark theme.
    shell.LogoUrl = "img/Logo_Dark.png";
    shell.LogoDarkUrl = "img/Logo_Light.png";
    shell.NavigationPlacement = ForgeNavigationPlacement.Topbar;
    shell.UseSharedMenu = true;
    shell.SharedMenuName = AdminMenuCatalog.MenuName;
    shell.ShowVersion = false;
});

services.AddScoped<IShellNavigation, InfernoCMS.Infrastructure.InfernoShellNavigation>();

services.AddIdentityNexus<ApplicationUser, ApplicationRole>(options =>
{
    options.BasePath = "/admin/membership";
    options.HomePath = "/admin";
    options.LogoutPath = "/Identity/Account/LogOut";
    options.AddPermissionSections();
});

// After every AddNetForgeComponents call, which registers the static BuildMenu catalog.
services.Replace(ServiceDescriptor.Scoped<INetForgeMenuCatalog, AdminMenuCatalog>());

services.ScopeUsersToTenant<ApplicationUser, int?>(user => user.TenantId, provider => TenantKey.OfNullable(CurrentTenantId.Resolve(provider)));
services.ScopeRolesToTenant<ApplicationRole, int?>(role => role.TenantId, provider => TenantKey.OfNullable(CurrentTenantId.Resolve(provider)));

// Every permission a module declares is a policy. Only policies named by other libraries are added by hand.
services.AddInfernoAuthorization();
services.Configure<AuthorizationOptions>(options =>
{
    options.AddInfernoWebPolicies();
    options.AddInfernoCmsPolicies();
    options.AddInfernoKourierPolicies();
});

#endregion Account / Identity

services.AddSingleton<IConfiguration>(configuration);

services
    .AddMemoryCache()
    .AddDistributedMemoryCache();

services.AddCors(options => options.AddPolicy("AllowAll", p => p
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader()));

services.AddRouting(routeOptions =>
{
    routeOptions.AppendTrailingSlash = true;
    routeOptions.LowercaseUrls = true;
});

services.AddFlatmate<Tenant, InfernoTenantResolver>();
services.AddFlatmateCircuit<Tenant>();
services.AddCurrentTenantCircuit();
services.AddScoped<CircuitHandler, TenantAdminImpersonationCircuitHandler>();

#region Themes

// After the NetForge, Identity and authorization setup above: Kameleon only fills in what the host has not.
services.AddScoped<IThemeTenantProvider, InfernoThemeTenantProvider>();
services.AddScoped<IThemeTenantDirectory, InfernoThemeTenantDirectory>();
services.AddKameleon(theme =>
{
    configuration.GetSection(KameleonOptions.SectionName).Bind(theme);

    // MainLayout is the site's own chrome: static themes restyle it, and it is used when no theme resolves.
    theme.HostLayout = typeof(MainLayout);
    theme.AdminLayout = typeof(Inferno.Web.Areas.Admin.Home.Shared.AdminLayout);

    // What every theme shows in a region when the page supplies nothing for it.
    theme.AddRegionContent<SiteBrand>(ThemeRegions.Header);
    theme.AddRegionContent<PublicNavigation>(ThemeRegions.PrimaryNavigation);
    theme.AddRegionContent<AutoBreadcrumbs>(ThemeRegions.Breadcrumbs);
    theme.AddRegionContent<PublicFooter>(ThemeRegions.Footer);
});

// Until installation has saved a connection, theme settings are kept in memory.
if (!string.IsNullOrWhiteSpace(connectionString))
{
    switch (databaseProvider)
    {
        case DatabaseProviders.Sqlite:
            services.AddKameleonSqlite(connectionString);
            break;
        case DatabaseProviders.Npgsql:
            services.AddKameleonNpgsql(connectionString);
            break;
        case DatabaseProviders.MySql:
            services.AddKameleonMySql(connectionString);
            break;
        default:
            services.AddKameleonSqlServer(connectionString);
            break;
    }

    // Registered after Kameleon so it starts after Kameleon has created its tables.
    services.AddHostedService<DemoThemeSeeder>();
}

#endregion Themes

services.AddCmsLocalization(databaseProvider, databaseInstalled ? connectionString : null);

// Plugins load here, before the container is built, because only now can they still add services.
builder.AddPluginz<InfernoPluginScope>(options =>
{
    options.RequireAuthentication = true;
    // Plugins load into the whole application, not one tenant, so only the host administrator may see or manage them.
    options.ReadPolicy = StandardPolicies.FullAccess;
    options.ManagePolicy = StandardPolicies.FullAccess;
});
services.AddPluginzWeb();
services.AddPluginzNuGet(nuget => nuget.TagFilter = "inferno-cms");
services.AddPluginzComponents();

services
    .AddControllersWithViews()
    .AddInfernoApplicationParts()
    .AddPluginzParts();

services.AddRazorPages().AddNewtonsoftJson();

services.AddRazorComponents()
    .AddInteractiveServerComponents();

services.AddGridKrafter();

services.AddResponseCompression(options =>
{
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
services.AddResponseCompression();

services.AddScoped<AuthenticationStateProvider, RevalidatingIdentityAuthenticationStateProvider<ApplicationUser>>();
services.AddDatabaseDeveloperPageExceptionFilter();

services.AddPickstack(configuration)
    .AddWebFilez(files => files
        .UseHostBlazor()
        .Server(server => server.MaxUploadBytes = 32 * 1024 * 1024))
    .AddVideo(video => video.DownloadIfMissing = true)
    .Pickstack
    .AddTinyMce8(editor => editor
        .WithHeight(520)
        .WithMinHeight(520)
        .ShowPromotion(false)
        .ShowMenubar()
        .WithPlugins(
            "accordion", "advlist", "anchor", "autolink", "autoresize", "autosave", "charmap", "code",
            "codesample", "directionality", "emoticons", "fullscreen", "help", "image",
            "importcss", "insertdatetime", "link", "lists", "media",
            "nonbreaking", "pagebreak", "preview", "quickbars", "save", "searchreplace",
            "table", "visualblocks", "visualchars", "wordcount")
        .WithToolbars(
            "undo redo | save print | preview fullscreen code",
            "blocks fontfamily fontsize | bold italic underline strikethrough | forecolor backcolor removeformat",
            "align | numlist bullist | outdent indent | lineheight | ltr rtl",
            "link anchor image media | table | accordion accordionremove | pagebreak codesample charmap emoticons"));

services.AddHttpContextAccessor();

services.AddHttpClient();

services.ConfigureInferno(configuration, inferno => inferno.PublicLayout = typeof(InfernoCMS.Shared.InfernoPublicLayout));

if (!string.IsNullOrWhiteSpace(connectionString))
{
    services.AddInfernoHangfire(databaseProvider, connectionString);
}
services.ConfigureNetForgeToastSounds(sounds => sounds.EnableSounds = true);

services.AddScoped<IFileRootProvider, InfernoBlogFileRootProvider>();
services.AddPageKrafter();
services.AddPageKrafterBlock<PageContentZoneBlock>();
services.AddPageKrafterFilePicker<PickstackFilePicker>();

// Email needs the installed connection. Until then there is no store and no public endpoints.
if (!string.IsNullOrWhiteSpace(connectionString))
{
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
    switch (databaseProvider)
    {
        case DatabaseProviders.Sqlite:
            services.AddKourierSqlite(connectionString);
            break;
        case DatabaseProviders.Npgsql:
            services.AddKourierNpgsql(connectionString);
            break;
        case DatabaseProviders.MySql:
            services.AddKourierMySql(connectionString);
            break;
        default:
            services.AddKourierSqlServer(connectionString);
            break;
    }
    services.AddKourierPageKrafter(addPageKrafter: false);
    services.AddKourierIdentity<ApplicationUser>();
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
}

// The blog is its own database. Until installation has saved a connection there is nothing to migrate.
if (!string.IsNullOrWhiteSpace(connectionString))
{
    services.AddScoped<IBlogTenantProvider, InfernoBlogTenantProvider>();
    services.AddScoped<BlogKrafter.Infrastructure.IBlogFileRootProvider, InfernoBlogFileRootProvider>();
    services.AddBlogKrafter(blog =>
    {
        blog.Title = "Blog";
        blog.PublicLayout = typeof(InfernoCMS.Shared.InfernoPublicLayout);
        blog.AdminLayout = typeof(AdminLayout);
    });
    switch (databaseProvider)
    {
        case DatabaseProviders.Sqlite:
            services.AddBlogKrafterSqlite(connectionString);
            break;
        case DatabaseProviders.Npgsql:
            services.AddBlogKrafterNpgsql(connectionString);
            break;
        case DatabaseProviders.MySql:
            services.AddBlogKrafterMySql(connectionString);
            break;
        default:
            services.AddBlogKrafterSqlServer(connectionString);
            break;
    }
}

#endregion Services

var app = builder.Build();

if (databaseInstalled && !EF.IsDesignTime)
{
    // Bring the database up to date on every start, so a new release never meets an old schema.
    // Installation applies the same migrations to a brand new database.
    using var migrationScope = app.Services.CreateScope();
    var database = migrationScope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database;
    var pendingMigrations = database.GetPendingMigrations().ToList();
    if (pendingMigrations.Count > 0)
    {
        app.Logger.LogInformation("Applying {Count} database migration(s): {Migrations}", pendingMigrations.Count, string.Join(", ", pendingMigrations));
        database.Migrate();
    }

    using var blog = migrationScope.ServiceProvider.GetRequiredService<BlogKrafter.Data.IBlogKrafterDbContextFactory>().GetContext();
    blog.Database.Migrate();
}

if (!databaseInstalled)
{
    app.Use(async (context, next) =>
    {
        var path = context.Request.Path;
        if (path.StartsWithSegments("/installation")
            || path.StartsWithSegments("/lib")
            || path.StartsWithSegments("/css")
            || path.StartsWithSegments("/img")
            || path.StartsWithSegments("/favicon.png")
            || path.StartsWithSegments("/_framework")
            || path.StartsWithSegments("/_blazor")
            || path.StartsWithSegments("/_content"))
        {
            await next();
            return;
        }

        context.Response.Redirect("/installation");
    });
}

#region Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseLocalize();

app.UseStaticFiles();
app.UsePluginz();
app.UseDefaultFiles();

// Before routing and authentication. Identity reads the user store while the cookie is validated,
// and that store needs the tenant Flatmate has already resolved.
app.UseFlatmate<Tenant>();

app.Use(async (context, next) =>
{
    var tenant = context.GetTenant<Tenant>();
    if (tenant is { SslEnabled: true } && !context.Request.IsHttps)
    {
        string target = !string.IsNullOrWhiteSpace(tenant.SecureUrl)
            ? tenant.GetPublicBaseUrl(null) + context.Request.PathBase + context.Request.Path + context.Request.QueryString
            : "https://" + context.Request.Host + context.Request.PathBase + context.Request.Path + context.Request.QueryString;
        context.Response.Redirect(target);
        return;
    }

    await next();
});

app.UseRouting();

app.UseAuthentication();
if (databaseInstalled)
{
    // Before authorization, so a switched tenant is judged as that tenant's administrator.
    app.UseHostTenant();
}

app.UseAuthorization();
app.UseAntiforgery();

app.UseInferno();

if (databaseInstalled)
{
    app.UseSecurityHeaders();
    app.UseKnownTenant();
    app.UseMediaGuard();

    // The blog is optional per tenant. A tenant that has switched it off has no /blog pages or feeds.
    app.Use(async (context, next) =>
    {
        if (context.Request.Path.StartsWithSegments("/blog")
            && !context.RequestServices.GetRequiredService<Inferno.Web.Configuration.SiteSettings>().EnableBlog)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        await next();
    });

    app.MapBlogKrafter();
}

if (databaseInstalled)
{
    app.Use(HangfireDashboardAuthorizationFilter.RedirectUnlessAllowed);
    app.MapHangfireDashboard(ScheduledJobs.DashboardPath, new DashboardOptions
    {
        Authorization = [new HangfireDashboardAuthorizationFilter()],
        AppPath = "/admin",
        DashboardTitle = "Scheduled tasks",
    });
    app.MapGet("/admin/scheduled-tasks", () => Results.Redirect(ScheduledJobs.DashboardPath));
    app.MapGet("/admin/scheduled-tasks/index", () => Results.Redirect(ScheduledJobs.DashboardPath));
}

app.MapIdentityNexus().RequireAuthorization(InfernoWebPolicies.MembershipManage);
// The log belongs to the whole application and its entries are not tagged by tenant, so only the host administrator may read it.
app.MapLogVue().RequireAuthorization(StandardPolicies.FullAccess);
app.MapLocalize();
app.MapKameleon();
app.MapGet("/admin/configuration/themes/index", () => Results.Redirect("/admin/themes"));
app.MapControllers();
app.MapPluginz();
app.MapGet("/admin/plugins", () => Results.Redirect("/pluginz"));
app.MapGet("/admin/plugins/index", () => Results.Redirect("/pluginz"));
app.MapAreaControllerRoute("admin_route", "Admin", "Admin/{controller}/{action}/{id?}");
app.MapRazorPages();
app.UsePickstack();
if (databaseInstalled)
{
    // Kourier's own document at /admin/email, plus the public unsubscribe and webhook endpoints.
    app.MapKourier();
}
// Endpoint routing only serves Blazor pages from assemblies it is told about.
// The interactive router discovers the same marker assemblies while navigating.
var routerAssemblies = DependoResolver.Instance
    .ResolveAll<IRouterAssemblyMarker>()
    .Select(marker => marker.GetType().Assembly)
    .Where(assembly => assembly != typeof(InfernoCMS.App).Assembly)
    .Append(typeof(Languages).Assembly)
    .Append(typeof(Plugins).Assembly)
    .Append(KameleonComponents.Assembly)
    .Concat(databaseInstalled ? [typeof(BlogKrafterComponents).Assembly] : [])
    .Concat(app.Services.GetRequiredService<IPluginWebAssemblies>().Assemblies)
    .Distinct()
    .ToArray();

app.MapNetForgeAssets();
app.MapRazorComponents<InfernoCMS.App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(routerAssemblies);

#endregion Pipeline

app.Run();