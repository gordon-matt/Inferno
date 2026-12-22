using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Dutch text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackNl : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "nl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Taak voor het leegmaken van het cachegeheugen" },
    };
}
