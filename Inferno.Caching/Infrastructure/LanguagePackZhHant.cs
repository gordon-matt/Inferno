using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Chinese (Traditional) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackZhHant : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "zh-Hant";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "清除快取工作" },
    };
}
