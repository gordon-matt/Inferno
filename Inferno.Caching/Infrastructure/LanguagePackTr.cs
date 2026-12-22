using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Turkish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackTr : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "tr";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Önbellek temizleme görevi" },
    };
}
