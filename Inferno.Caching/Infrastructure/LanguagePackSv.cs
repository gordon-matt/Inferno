using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Swedish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackSv : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "sv";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Uppgift för att tömma cacheminnet" },
    };
}
