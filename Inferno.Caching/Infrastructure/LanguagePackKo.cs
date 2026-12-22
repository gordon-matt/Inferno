using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Korean text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackKo : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ko";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "캐시 지우기 작업" },
    };
}
