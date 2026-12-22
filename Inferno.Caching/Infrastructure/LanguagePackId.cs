using Localize;

namespace Inferno.Caching.Infrastructure;

/// <summary>
/// Indonesian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackId : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "id";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { CachingLocalizableStrings.ClearCacheTask, "Tugas bersihkan singgahan" },
    };
}
