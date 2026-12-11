using System.Reflection;
using Dependo;
using Localize;
using Microsoft.Extensions.DependencyInjection;

namespace Inferno.Web.Localization;

/// <summary>Registers every <see cref="LocalizePackAttribute"/> pack in an assembly.</summary>
public static class LanguagePackRegistration
{
    /// <summary>Registers each pack as a singleton <see cref="ILanguagePack"/>.</summary>
    /// <param name="builder">The container being filled.</param>
    /// <param name="assembly">The assembly whose packs are registered.</param>
    public static void Register(IContainerBuilder builder, Assembly assembly)
    {
        foreach (Type type in assembly.GetTypes())
        {
            if (!IsPack(type))
            {
                continue;
            }

            builder.Register(typeof(ILanguagePack), type, ServiceLifetime.Singleton);
        }
    }

    /// <summary>Registers each pack on an <see cref="IServiceCollection"/>, for a plugin that is not scanned as a registrar.</summary>
    /// <param name="services">The host service collection.</param>
    /// <param name="assembly">The assembly whose packs are registered.</param>
    public static void Register(IServiceCollection services, Assembly assembly)
    {
        foreach (Type type in assembly.GetTypes())
        {
            if (!IsPack(type))
            {
                continue;
            }

            services.AddSingleton(typeof(ILanguagePack), type);
        }
    }

    private static bool IsPack(Type type) =>
        type is { IsClass: true, IsAbstract: false }
        && typeof(ILanguagePack).IsAssignableFrom(type)
        && type.GetCustomAttribute<LocalizePackAttribute>() is not null;
}
