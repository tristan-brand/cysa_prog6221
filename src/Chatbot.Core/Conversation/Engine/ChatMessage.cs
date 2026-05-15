namespace Chatbot.Core.Conversation.Engine;

/// <summary>
/// Represents a message exchanged between two conversation hosts.
/// </summary>
/// <author>Tristan Brand</author>
public class ChatMessage(string body, Guid src_id, string src_name, Guid dest_id)
{
    /// <summary>
    /// Gets the unique identifier for this message instance.
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>
    /// Gets the identifier of the host that sent the message.
    /// </summary>
    public Guid SourceId { get; } = src_id;

    /// <summary>
    /// Gets the display name of the message sender.
    /// </summary>
    public string SourceName { get; } = src_name;

    /// <summary>
    /// Gets the identifier of the host that should receive the message.
    /// </summary>
    public Guid DestId { get; } = dest_id;

    /// <summary>
    /// Gets the message content.
    /// Leading and trailing whitespace is removed during construction.
    /// </summary>
    public string Body { get; } = body?.Trim() ?? string.Empty;

    /// <summary>
    /// Gets the UTC timestamp recorded when the message was created.
    /// </summary>
    public DateTime SentAtUtc { get; } = DateTime.UtcNow;
}
