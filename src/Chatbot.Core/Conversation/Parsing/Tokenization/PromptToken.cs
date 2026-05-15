using Chatbot.Core.Config.Models;

namespace Chatbot.Core.Conversation.Parsing.Tokenization;

/// <summary>
/// Represents recognized evidence from a user prompt, including any configured response links.
/// </summary>
/// <param name="Value">The normalized token or phrase text.</param>
/// <param name="Kind">The token role used by the parser.</param>
/// <param name="Category">The configured topic or conversation category for the token.</param>
/// <param name="MatchRole">The configured matching role, such as topic evidence or conversation control.</param>
/// <param name="Links">Weighted response links contributed by this token.</param>
/// <param name="StartIndex">The zero-based word index where the token begins in the normalized prompt.</param>
/// <param name="Length">The number of normalized words covered by the token.</param>
/// <author>Tristan Brand</author>
public sealed record PromptToken(
    string Value,
    TokenKind Kind,
    string Category,
    string MatchRole,
    IReadOnlyList<KeywordResponseLink> Links,
    int StartIndex,
    int Length
)
{
    public static PromptToken Lexical(string value, int startIndex)
        => new(
            value,
            TokenKind.Lexical,
            string.Empty,
            string.Empty,
            [],
            startIndex,
            1);
}
