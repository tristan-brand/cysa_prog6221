using Chatbot.Core.Config.Models;

namespace Chatbot.Core.Conversation.Parsing.Tokenization;

/// <summary>
/// Represents one configured keyword or alias phrase prepared for tokenizer matching.
/// </summary>
/// <author>Tristan Brand</author>
public sealed record PhraseCandidate(
    string Value,
    IReadOnlyList<string> Words,
    string Category,
    string MatchRole,
    IReadOnlyList<KeywordResponseLink> Links
)
{
    public int Length => Words.Count;

    public TokenKind TokenKind => Length > 1
        ? TokenKind.Phrase
        : TokenKind.Keyword;
}
