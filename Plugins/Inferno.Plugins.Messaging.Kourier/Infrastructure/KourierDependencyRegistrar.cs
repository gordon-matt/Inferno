using Dependo;
using Inferno.Web.Infrastructure;
using Inferno.Web.Messaging;
using Inferno.Web.Messaging.Services;
using Microsoft.Extensions.Configuration;

namespace Inferno.Plugins.Kourier.Infrastructure;

/// <summary>
/// Replaces Inferno's SMTP sender and message queue after the host registrars have run.
/// Dependo applies registrars after <c>IServiceCollection</c>, so the plugin has to register here as well.
/// </summary>
public sealed class KourierDependencyRegistrar : IDependencyRegistrar
{
    /// <inheritdoc />
    public int Order => 100;

    /// <inheritdoc />
    public void Register(IContainerBuilder builder, ITypeFinder typeFinder, IConfiguration configuration)
    {
        if (string.IsNullOrWhiteSpace(DataSettingsManager.LoadSettings().ConnectionString))
        {
            return;
        }

        builder.Register<IEmailSender, KourierEmailSenderShim>(ServiceLifetime.Scoped);
        builder.Register<IMessageService, KourierMessageServiceShim>(ServiceLifetime.Transient);
        builder.Register<IQueuedMessageProvider, KourierMessageServiceShim>(ServiceLifetime.Transient);
    }
}
