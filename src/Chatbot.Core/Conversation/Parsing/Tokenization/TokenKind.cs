namespace Chatbot.Core.Conversation.Parsing.Tokenization;

/// <summary>
/// Identifies the role a token plays in prompt interpretation.
/// </summary>
/// <author>Tristan Brand</author>
public enum TokenKind
{
    /// <summary>
    /// A plain normalized word with no configured response links.
    /// </summary>
    Lexical,

    /// <summary>
    /// A single-word configured keyword or alias.
    /// </summary>
    Keyword,

    /// <summary>
    /// A configured multi-word keyword or alias phrase.
    /// </summary>
    Phrase
}
