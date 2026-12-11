using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Polish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackPl : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "pl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Zadanie czyszczenia pamięci podręcznej" },
    };
}
