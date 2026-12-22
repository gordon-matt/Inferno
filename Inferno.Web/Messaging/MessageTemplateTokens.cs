using System.Text.Json;
using Ardalis.Result;

namespace Inferno.Web.Messaging;

/// <summary>
/// The placeholder list stored on a message template. Authors insert these strings; Liquid fills them when the email is sent.
/// A bare name such as <c>FirstName</c> is stored as <c>{{ FirstName }}</c>.
/// </summary>
public static class MessageTemplateTokens
{
    /// <summary>The longest canonical token that <see cref="Normalize"/> accepts.</summary>
    public const int MaxLength = 200;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false,
    };

    /// <summary>Reads a JSON array of token strings. Blank JSON, invalid JSON, and a null array all return an empty list.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The tokens, or an empty list.</returns>
    public static IReadOnlyList<string> Read(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json, JsonOptions) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Writes <paramref name="tokens"/> as a JSON array. <see langword="null"/> is written as an empty array.</summary>
    /// <param name="tokens">The tokens to store.</param>
    /// <returns>The JSON.</returns>
    public static string Write(IReadOnlyList<string> tokens) =>
        JsonSerializer.Serialize(tokens ?? [], JsonOptions);

    /// <summary>The Liquid variable names declared on a template, such as <c>FirstName</c> for <c>{{ FirstName }}</c>.</summary>
    /// <param name="json">The stored token JSON.</param>
    /// <returns>The distinct variable names, in the stored order.</returns>
    public static IReadOnlyList<string> Names(string json)
    {
        var names = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (string token in Read(json))
        {
            string name = VariableName(token);
            if (name is not null && seen.Add(name))
            {
                names.Add(name);
            }
        }

        return names;
    }

    /// <summary>
    /// The declared token names that <paramref name="supplied"/> does not include.
    /// An empty declared list requires nothing. A supplied token with an empty value still counts as supplied.
    /// </summary>
    /// <param name="declaredJson">The template's stored token JSON.</param>
    /// <param name="supplied">The values the sender passed.</param>
    /// <returns>The missing names.</returns>
    public static IReadOnlyList<string> Missing(string declaredJson, IEnumerable<Token> supplied)
    {
        var provided = new HashSet<string>(StringComparer.Ordinal);
        foreach (Token token in supplied ?? [])
        {
            string name = VariableName(token?.Key);
            if (name is not null)
            {
                provided.Add(name);
            }
        }

        return Names(declaredJson).Where(name => !provided.Contains(name)).ToList();
    }

    /// <summary>The Liquid variable a token fills. <c>{{ FirstName }}</c> and <c>FirstName</c> both mean <c>FirstName</c>.</summary>
    /// <param name="key">The token key or tag.</param>
    /// <returns>The variable name, or <see langword="null"/> when <paramref name="key"/> is not a Liquid identifier.</returns>
    public static string VariableName(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return null;
        }

        string trimmed = key.Trim();
        if (trimmed.StartsWith("{{", StringComparison.Ordinal) && trimmed.EndsWith("}}", StringComparison.Ordinal))
        {
            trimmed = trimmed[2..^2].Trim();
        }

        int length = IdentifierLength(trimmed);
        return length == 0 ? null : trimmed[..length];
    }

    /// <summary>
    /// Trims each token, drops blanks, and stores a bare name or a <c>{{ }}</c> tag as <c>{{ name }}</c>.
    /// A filter after the name, such as <c>{{ FirstName | upcase }}</c>, is kept inside the tag.
    /// Duplicates, tokens longer than <see cref="MaxLength"/>, and anything that is not a Liquid identifier are invalid.
    /// </summary>
    /// <param name="tokens">The tokens an author entered. <see langword="null"/> normalizes to an empty list.</param>
    /// <returns>The canonical tokens, or invalid with the token identifier.</returns>
    public static Result<IReadOnlyList<string>> Normalize(IEnumerable<string> tokens)
    {
        var normalized = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (string raw in tokens ?? [])
        {
            string text = raw?.Trim() ?? string.Empty;
            if (text.Length == 0)
            {
                continue;
            }

            if (!TryCanonical(text, out string canonical))
            {
                return Result<IReadOnlyList<string>>.Invalid(new ValidationError
                {
                    Identifier = "Tokens",
                    ErrorMessage = Localization.LocalText.Format(InfernoWebLocalizableStrings.Validation.TokenNotLiquid, text),
                });
            }

            if (canonical.Length > MaxLength)
            {
                return Result<IReadOnlyList<string>>.Invalid(new ValidationError
                {
                    Identifier = "Tokens",
                    ErrorMessage = Localization.LocalText.Format(InfernoWebLocalizableStrings.Validation.TokenTooLong, text),
                });
            }

            if (!seen.Add(canonical))
            {
                return Result<IReadOnlyList<string>>.Invalid(new ValidationError
                {
                    Identifier = "Tokens",
                    ErrorMessage = Localization.LocalText.Format(InfernoWebLocalizableStrings.Validation.TokenAlreadyListed, canonical),
                });
            }

            normalized.Add(canonical);
        }

        return Result<IReadOnlyList<string>>.Success(normalized);
    }

    private static bool TryCanonical(string text, out string canonical)
    {
        canonical = null;
        string inner;
        if (text.StartsWith("{{", StringComparison.Ordinal) && text.EndsWith("}}", StringComparison.Ordinal) && text.Length >= 4)
        {
            inner = text[2..^2].Trim();
        }
        else if (IsIdentifier(text))
        {
            inner = text;
        }
        else
        {
            return false;
        }

        if (inner.Length == 0 || inner.IndexOfAny(['{', '}', '\r', '\n']) >= 0 || !StartsWithIdentifier(inner))
        {
            return false;
        }

        canonical = "{{ " + inner + " }}";
        return true;
    }

    private static bool StartsWithIdentifier(string text)
    {
        int length = IdentifierLength(text);
        if (length == 0)
        {
            return false;
        }

        if (length == text.Length)
        {
            return true;
        }

        char next = text[length];
        return char.IsWhiteSpace(next) || next == '|';
    }

    private static bool IsIdentifier(string text) => IdentifierLength(text) == text.Length;

    private static int IdentifierLength(string text)
    {
        if (text.Length == 0 || !(char.IsAsciiLetter(text[0]) || text[0] == '_'))
        {
            return 0;
        }

        int length = 1;
        while (length < text.Length && (char.IsAsciiLetterOrDigit(text[length]) || text[length] == '_'))
        {
            length++;
        }

        return length;
    }
}