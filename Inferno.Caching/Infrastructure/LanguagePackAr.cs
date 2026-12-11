using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Arabic text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackAr : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ar";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "مهمة مسح التخزين المؤقت" },
    };
}
