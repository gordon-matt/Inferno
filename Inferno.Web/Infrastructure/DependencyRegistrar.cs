using Autofac;
using Dependo;
using Dependo.Autofac;
using Inferno.Tasks;
using Localize;
using Inferno.Web.Areas.Admin;
using Inferno.Web.Configuration;
using Inferno.Web.Configuration.Services;
using Inferno.Web.Navigation;
using Inferno.Web.Scheduling;
using Inferno.Web.Security.Membership;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Inferno.Web.Infrastructure;

/// <summary>Registers Inferno.Web services, and the Autofac source that loads <see cref="ISettings"/> for the current tenant.</summary>
public class DependencyRegistrar : IDependencyRegistrar, IAutofacDependencyRegistrar
{
    #region IDependencyRegistrar Members

    /// <inheritdoc />
    public void Register(IContainerBuilder builder, ITypeFinder typeFinder, IConfiguration configuration)
    {
        builder.RegisterInstance(DataSettingsManager.LoadSettings());

        builder.Register<IRouterAssemblyMarker, RouterAssemblyMarker>(ServiceLifetime.Singleton);

        builder.Register<IWebHelper, WebHelper>(ServiceLifetime.Scoped);
        builder.Register<IWorkContext, WorkContext>(ServiceLifetime.Scoped);
        builder.RegisterSelf<Tenants.TenantAdminImpersonation>(ServiceLifetime.Scoped);

        // Security
        builder.Register<Security.Permissions.IPermissionProvider, Security.Permissions.InfernoWebPermissionProvider>(ServiceLifetime.Singleton);

        // Configuration
        builder.Register<ISettingService, DefaultSettingService>(ServiceLifetime.Transient);
        builder.Register<ISettings, SiteSettings>(ServiceLifetime.Scoped);
        builder.Register<ISettings, MembershipSettings>(ServiceLifetime.Scoped);
        builder.Register<ISettings, Messaging.Configuration.SmtpSettings>(ServiceLifetime.Scoped);

        builder.Register<Events.IEventPublisher, Events.EventPublisher>(ServiceLifetime.Scoped);
        builder.Register<Events.ISubscriptionService, Events.SubscriptionService>(ServiceLifetime.Scoped);
        builder.Register<Messaging.Services.IEmailSender, Messaging.Services.DefaultEmailSender>(ServiceLifetime.Scoped);
        builder.Register<Messaging.ITokenizer, Messaging.Tokenizer>(ServiceLifetime.Singleton);
        builder.Register<Messaging.Services.IMessageTemplateService, Messaging.Services.MessageTemplateService>(ServiceLifetime.Transient);
        builder.Register<Messaging.Services.IMessageTemplateVersionService, Messaging.Services.MessageTemplateVersionService>(ServiceLifetime.Transient);
        builder.Register<Messaging.Services.IMessageTemplateRendererService, Messaging.Services.MessageTemplateRenderer>(ServiceLifetime.Transient);
        builder.Register<Messaging.Services.ITemplateEmailSender, Messaging.Services.TemplateEmailSender>(ServiceLifetime.Transient);
        builder.Register<Messaging.Services.IMessageService, Messaging.Services.MessageService>(ServiceLifetime.Transient);
        builder.Register<Messaging.IQueuedMessageProvider, Messaging.Services.MessageService>(ServiceLifetime.Transient);
        builder.Register<ITask, Messaging.ProcessQueuedMailTask>(ServiceLifetime.Singleton);

        // Navigation
        builder.Register<INavigationManager, NavigationManager>(ServiceLifetime.Transient);
        builder.Register<INavigationProvider, AdminNavigationProvider>(ServiceLifetime.Singleton);
        builder.RegisterSelf<Security.Permissions.PermissionVisibility>(ServiceLifetime.Scoped);
        builder.RegisterSelf<AdminLinkAccess>(ServiceLifetime.Scoped);
        builder.Register<Dashboard.IDashboardBoardStore, Dashboard.DashboardBoardStore>(ServiceLifetime.Scoped);

        // Work Context State Providers
        builder.Register<IWorkContextStateProvider, CurrentUserStateProvider>(ServiceLifetime.Transient);
        builder.Register<IWorkContextStateProvider, Localization.CurrentCultureCodeStateProvider>(ServiceLifetime.Transient);

        builder.Register<Localization.IWebCultureManager, Localization.WebCultureManager>(ServiceLifetime.Scoped);
        builder.Register<Localization.Services.ICultureSelector, Localization.Services.CookieCultureSelector>(ServiceLifetime.Singleton);

        // Localization
        Localization.LanguagePackRegistration.Register(builder, typeof(DependencyRegistrar).Assembly);

        // User Profile Providers
        builder.Register<IUserProfileProvider, AccountUserProfileProvider>(ServiceLifetime.Singleton);

        // Admin screens
        builder.Register<Areas.Admin.Tenants.Services.ITenantAdminService, Areas.Admin.Tenants.Services.TenantAdminService>(ServiceLifetime.Scoped);
        builder.Register<Areas.Admin.Configuration.Services.ISettingsAdminService, Areas.Admin.Configuration.Services.SettingsAdminService>(ServiceLifetime.Scoped);
        builder.Register<ISettingsSection, Areas.Admin.Configuration.ScheduledTasksSection>(ServiceLifetime.Scoped);
        builder.Register<IScheduledJobService, ScheduledJobService>(ServiceLifetime.Scoped);
    }

    /// <inheritdoc />
    public void Register(ContainerBuilder builder, ITypeFinder typeFinder, IConfiguration configuration) =>
        builder.RegisterModule<ConfigurationModule>();

    /// <inheritdoc />
    public int Order => 0;

    #endregion IDependencyRegistrar Members
}