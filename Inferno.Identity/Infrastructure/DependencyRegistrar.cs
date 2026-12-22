using Dependo;
using Localize;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Inferno.Identity.Infrastructure;

/// <inheritdoc cref="IDependencyRegistrar" />
public class DependencyRegistrar : IDependencyRegistrar
{
    #region IDependencyRegistrar Members

    /// <inheritdoc />
    public void Register(IContainerBuilder builder, ITypeFinder typeFinder, IConfiguration configuration) =>
        Inferno.Web.Localization.LanguagePackRegistration.Register(builder, typeof(DependencyRegistrar).Assembly);

    /// <inheritdoc />
    public int Order => 0;

    #endregion IDependencyRegistrar Members
}