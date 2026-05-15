using System.Text.RegularExpressions;

namespace Chatbot.Core.Conversation.Parsing.Tokenization;

/// <summary>
/// Applies shared normalization rules to configured phrases and user prompts.
/// </summary>
/// <author>Tristan Brand</author>
public static partial class TextNormalizer
{
    public static IReadOnlyList<string> NormalizeToWords(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return [];

        string lowered = value.ToLowerInvariant();
        string normalized = NonWordPattern().Replace(lowered, " ");
        normalized = WhitespacePattern().Replace(normalized, " ").Trim();

        if (normalized.Length == 0)
            return [];

        return normalized
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(NormalizeWord)
            .Where(word => !string.IsNullOrWhiteSpace(word))
            .ToList();
    }

    public static string NormalizePhrase(string value)
        => string.Join(' ', NormalizeToWords(value));

    private static string NormalizeWord(string word)
    {
        if (word.EndsWith("ies", StringComparison.OrdinalIgnoreCase) && word.Length > 4)
            return word[..^3] + "y";

        if (word.EndsWith("es", StringComparison.OrdinalIgnoreCase) && word.Length > 4)
        {
            string withoutEs = word[..^2];

            if (word.EndsWith("ches", StringComparison.OrdinalIgnoreCase) ||
                word.EndsWith("shes", StringComparison.OrdinalIgnoreCase) ||
                word.EndsWith("xes", StringComparison.OrdinalIgnoreCase) ||
                word.EndsWith("zes", StringComparison.OrdinalIgnoreCase) ||
                word.EndsWith("sses", StringComparison.OrdinalIgnoreCase))
            {
                return withoutEs;
            }
        }

        if (word.EndsWith('s') && word.Length > 3)
        {
            return word[..^1];
        }

        return word;
    }

    [GeneratedRegex(@"[^a-zA-Z0-9']+", RegexOptions.CultureInvariant)]
    private static partial Regex NonWordPattern();

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant)]
    private static partial Regex WhitespacePattern();
}
