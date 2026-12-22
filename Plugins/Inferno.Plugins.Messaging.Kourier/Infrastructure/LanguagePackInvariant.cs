using Localize;

namespace Inferno.Plugins.Kourier.Infrastructure;

/// <summary>English text for the Kourier plugin's Inferno menu.</summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>
    {
        { KourierPluginStrings.Title, "Email" },
    };
}
