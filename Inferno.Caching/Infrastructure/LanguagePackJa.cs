using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Japanese text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackJa : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ja";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "キャッシュ消去タスク" },
    };
}
