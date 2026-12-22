using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>English text for the cache library.</summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Clear Cache Task" },
    };
}
