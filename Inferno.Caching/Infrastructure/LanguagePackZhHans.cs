using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Chinese (Simplified) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackZhHans : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "zh-Hans";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "清除缓存任务" },
    };
}
