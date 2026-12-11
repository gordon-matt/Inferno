using System.Globalization;
using Localize;

namespace Inferno.Web.Localization;

/// <summary>Reads a catalog key for the current culture. A host that has not started returns the key.</summary>
public static class LocalText
{
    /// <summary>The current culture's text for <paramref name="key"/>.</summary>
    /// <param name="key">A catalog key.</param>
    /// <returns>The translated text, or <paramref name="key"/> when it cannot be resolved.</returns>
    public static string Get(string key) => LocalizeRuntime.GetString(key);

    /// <summary>
    /// Formats <paramref name="key"/> with <paramref name="arguments"/>.
    /// When the key cannot be resolved, the key is returned and the arguments are not applied.
    /// </summary>
    /// <param name="key">A catalog key whose text contains the same placeholders as <paramref name="arguments"/>.</param>
    /// <param name="arguments">The values for {0}, {1}, and so on.</param>
    /// <returns>The formatted text, or <paramref name="key"/>.</returns>
    public static string Format(string key, params object[] arguments)
    {
        string template = LocalizeRuntime.GetString(key);
        if (string.Equals(template, key, StringComparison.Ordinal) || !template.Contains('{'))
        {
            return template;
        }

        return string.Format(CultureInfo.CurrentUICulture, template, arguments);
    }
}
