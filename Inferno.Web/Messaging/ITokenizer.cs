using Extenso;
using Fluid;
using Fluid.Values;
using Microsoft.Extensions.Logging;

namespace Inferno.Web.Messaging;

/// <summary>
/// Fills a message template. Liquid tags such as <c>{{ FirstName }}</c> are rendered with Fluid.
/// Older templates use <c>[FirstName]</c>. Those brackets are filled even when the rest of the text is not valid Liquid.
/// Invalid Liquid, or a render failure, is logged and the bracket-filled text is returned.
/// </summary>
public interface ITokenizer
{
    /// <summary>
    /// Renders <paramref name="template"/> with <paramref name="tokens"/>.
    /// A token is HTML-encoded only when <paramref name="htmlEncode"/> is <see langword="true"/> and <see cref="Token.HtmlEncoded"/> is set.
    /// A key that is not a Liquid identifier is skipped. <see cref="OperationCanceledException"/> is not caught.
    /// </summary>
    /// <param name="template">The template text. Null or whitespace is returned as it is.</param>
    /// <param name="tokens">The values to bind. Null throws.</param>
    /// <param name="htmlEncode">Whether values marked <see cref="Token.HtmlEncoded"/> are encoded before rendering.</param>
    /// <returns>The rendered text, or <paramref name="template"/> when it is not rendered.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="tokens"/> is <see langword="null"/>.</exception>
    string Replace(string template, IEnumerable<Token> tokens, bool htmlEncode);
}

/// <inheritdoc cref="ITokenizer" />
public class Tokenizer : ITokenizer
{
    private readonly FluidParser parser = new();
    private readonly ILogger<Tokenizer> logger;

    /// <summary>Creates the tokenizer.</summary>
    /// <param name="logger">Receives a warning when a template is left unchanged.</param>
    public Tokenizer(ILogger<Tokenizer> logger)
    {
        this.logger = logger;
    }

    /// <inheritdoc />
    public string Replace(string template, IEnumerable<Token> tokens, bool htmlEncode)
    {
        if (string.IsNullOrWhiteSpace(template))
        {
            return template;
        }

        ArgumentNullException.ThrowIfNull(tokens);

        var list = tokens as IList<Token> ?? tokens.ToList();
        string withBrackets = ReplaceBrackets(template, list, htmlEncode);
        if (!withBrackets.Contains("{{", StringComparison.Ordinal) && !withBrackets.Contains("{%", StringComparison.Ordinal))
        {
            return withBrackets;
        }

        if (!parser.TryParse(withBrackets, out var fluid, out string error))
        {
            logger.LogWarning("A message template was not rendered as Liquid, so only bracket tokens were replaced. {Error}", error);
            return withBrackets;
        }

        var context = new TemplateContext();
        foreach (var token in list)
        {
            string name = VariableName(token.Key);
            if (name is not null)
            {
                context.SetValue(name, new StringValue(Encode(token, htmlEncode)));
            }
        }

        try
        {
            return fluid.Render(context);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "A message template could not be rendered as Liquid, so only bracket tokens were replaced.");
            return withBrackets;
        }
    }

    /// <summary>Older saved templates use <c>[Name]</c> rather than Liquid, so that form is filled before Fluid runs.</summary>
    private static string ReplaceBrackets(string template, IList<Token> tokens, bool htmlEncode)
    {
        foreach (Token token in tokens)
        {
            string bracket = BracketForm(token.Key);
            if (bracket is null || !template.Contains(bracket, StringComparison.Ordinal))
            {
                continue;
            }

            template = template.Replace(bracket, Encode(token, htmlEncode), StringComparison.Ordinal);
        }

        return template;
    }

    private static string BracketForm(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return null;
        }

        string trimmed = key.Trim();
        if (trimmed.Length > 2 && trimmed[0] == '[' && trimmed[^1] == ']')
        {
            return trimmed;
        }

        string name = VariableName(trimmed);
        if (name is null)
        {
            return null;
        }

        return "[" + name + "]";
    }

    /// <summary>The Liquid variable a token fills. <c>{{ FirstName }}</c> and <c>FirstName</c> both mean <c>FirstName</c>.</summary>
    private static string VariableName(string key)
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

        if (trimmed.Length == 0 || !(char.IsAsciiLetter(trimmed[0]) || trimmed[0] == '_'))
        {
            return null;
        }

        int length = 1;
        while (length < trimmed.Length && (char.IsAsciiLetterOrDigit(trimmed[length]) || trimmed[length] == '_'))
        {
            length++;
        }

        return trimmed[..length];
    }

    private static string Encode(Token token, bool htmlEncode)
    {
        string value = token.Value ?? string.Empty;
        if (htmlEncode && token.HtmlEncoded)
        {
            value = value.HtmlEncode();
        }

        return value;
    }
}