using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Hebrew text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackHe : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "he";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "משימת ניקוי המטמון" },
    };
}
