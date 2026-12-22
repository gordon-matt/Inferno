using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Portuguese (Portugal) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackPtPT : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "pt-PT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Limpar a cache" },
    };
}
