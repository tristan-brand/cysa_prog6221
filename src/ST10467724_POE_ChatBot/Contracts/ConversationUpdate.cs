using ST10467724_POE_ChatBot.Core;

namespace ST10467724_POE_ChatBot.Contracts;

/// <summary>
/// Represents a published conversation update containing the latest transcript snapshot
/// and the message that triggered the update.
/// </summary>
/// <param name="History">The full conversation history at the time of publication.</param>
/// <param name="LatestMessage">The message that was just added to the conversation.</param>
/// <author>Tristan Brand</author>
public sealed record ConversationUpdate(
    IReadOnlyList<ChatMessage> History,
    ChatMessage LatestMessage
);
