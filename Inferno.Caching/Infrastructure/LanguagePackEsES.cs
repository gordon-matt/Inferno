using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Spanish (Spain) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackEsES : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "es-ES";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Vaciar la caché" },
    };
}
