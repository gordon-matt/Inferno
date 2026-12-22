using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Portuguese (Brazil) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackPtBR : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "pt-BR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Limpar o cache" },
    };
}
