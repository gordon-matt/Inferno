using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// French (Canada) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackFrCA : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "fr-CA";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Vider la mémoire cache" },
    };
}
