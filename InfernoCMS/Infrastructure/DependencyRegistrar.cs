using Dependo;
using Localize;
using Inferno.Security.Membership;
using InfernoCMS.Identity.Services;

namespace InfernoCMS.Infrastructure;

/// <summary>Registers the CMS database factory, repositories, membership service, tenant cleaner, and invariant language pack.</summary>
public class DependencyRegistrar : IDependencyRegistrar
{
    /// <inheritdoc />
    public int Order => 1;

    /// <inheritdoc />
    public void Register(IContainerBuilder builder, ITypeFinder typeFinder, IConfiguration configuration)
    {
        builder.Register<IDbContextFactory, InfernoCMS.Services.DataSettingsDbContextFactory>(ServiceLifetime.Singleton);
        builder.RegisterGeneric(typeof(IRepository<>), typeof(EntityFrameworkRepository<>), ServiceLifetime.Scoped);

        // Services
        builder.Register<IMembershipService, MembershipService>(ServiceLifetime.Transient);
        builder.Register<Inferno.Web.Tenants.ITenantDataCleaner, InfernoCMS.Services.TenantDataCleaner>(ServiceLifetime.Scoped);

        // Localization. The host pack and the membership permission screen live in different assemblies.
        Inferno.Web.Localization.LanguagePackRegistration.Register(builder, typeof(DependencyRegistrar).Assembly);
        Inferno.Web.Localization.LanguagePackRegistration.Register(builder, typeof(InfernoCMS.Identity.Permissions.PermissionsSection).Assembly);
    }
}