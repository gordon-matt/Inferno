using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Hindi text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackHi : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "hi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "अस्थायी स्मृति साफ़ करने का कार्य" },
    };
}
