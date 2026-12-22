using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Spanish (Mexico) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackEsMX : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "es-MX";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Borrar el caché" },
    };
}
