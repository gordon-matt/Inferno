using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Russian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackRu : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ru";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Задача очистки кэша" },
    };
}
