using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// English text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackEn : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "en";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Clear Cache Task" },
    };
}
