using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Italian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackIt : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "it";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Attività di svuotamento della cache" },
    };
}
