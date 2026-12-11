using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Vietnamese text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackVi : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "vi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Tác vụ xóa bộ nhớ đệm" },
    };
}
