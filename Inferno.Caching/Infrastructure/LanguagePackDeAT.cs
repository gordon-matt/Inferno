using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// German (Austria) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackDeAT : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "de-AT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Zwischenspeicher leeren" },
    };
}
