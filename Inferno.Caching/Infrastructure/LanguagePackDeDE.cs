using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// German (Germany) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackDeDE : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "de-DE";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Cache leeren" },
    };
}
