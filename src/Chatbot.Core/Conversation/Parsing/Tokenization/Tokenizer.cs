using System.Text.RegularExpressions;

namespace Chatbot.Core.Conversation.Parsing.Tokenization;

/// <summary>
/// Splits raw prompt text into normalized token values used by parser components.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class Tokenizer
{
    private static readonly Regex TokenPattern = new(
        @"[a-zA-Z0-9]+(?:'[a-zA-Z0-9]+)?",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public List<Token> Tokenize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return [];

        var values = TokenPattern
            .Matches(input.ToLowerInvariant())
            .Select(match => match.Value)
            .SelectMany(ExpandTokenVariants)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(value => new Token(value))
            .ToList();

        return values;
    }

    private static IEnumerable<string> ExpandTokenVariants(string token)
    {
        yield return token;

        foreach (var normalized in GetNormalizedVariants(token))
            yield return normalized;
    }

    private static IEnumerable<string> GetNormalizedVariants(string token)
    {
        if (token.EndsWith("ies", StringComparison.OrdinalIgnoreCase) && token.Length > 4)
        {
            yield return token[..^3] + "y";
            yield break;
        }

        if (token.EndsWith("es", StringComparison.OrdinalIgnoreCase) && token.Length > 4)
        {
            var withoutEs = token[..^2];

            if (token.EndsWith("ches", StringComparison.OrdinalIgnoreCase) ||
                token.EndsWith("shes", StringComparison.OrdinalIgnoreCase) ||
                token.EndsWith("xes", StringComparison.OrdinalIgnoreCase) ||
                token.EndsWith("zes", StringComparison.OrdinalIgnoreCase) ||
                token.EndsWith("sses", StringComparison.OrdinalIgnoreCase))
            {
                yield return withoutEs;
                yield break;
            }
        }

        if (token.EndsWith("s", StringComparison.OrdinalIgnoreCase) && token.Length > 3)
        {
            yield return token[..^1];
        }
    }
}
