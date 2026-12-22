using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// French (France) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackFrFR : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "fr-FR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Vider le cache" },
    };
}
