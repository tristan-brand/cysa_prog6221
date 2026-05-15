namespace Chatbot.Core.Conversation.Parsing.Tokenization;

/// <summary>
/// Supports the chatbot application runtime.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class Token(string text)
{
    public string Value { get; } = text;

}