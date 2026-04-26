using ST10467724_POE_ChatBot.Contracts;

namespace ST10467724_POE_ChatBot.Core;

/// <summary>
/// Represents a participant in a conversation session.
/// A host can connect to a session, receive messages, and produce conversational turns.
/// </summary>
/// <author>Tristan Brand</author>
public abstract class Host(string name)
{
    /// <summary>
    /// Defines the connection state of a host within a session lifecycle.
    /// </summary>
    /// <author>Tristan Brand</author>
    public enum ConnectionStatus
    {
        CONNECTED,
        DISCONNECTED,
        OFFLINE
    }

    /// <summary>
    /// Gets the unique identifier for this host instance.
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>
    /// Gets the display name of the host.
    /// </summary>
    public string Name { get; private set; } = name;

    /// <summary>
    /// Gets the current connection status of the host.
    /// </summary>
    public ConnectionStatus Status { get; private set; } = ConnectionStatus.OFFLINE;

    /// <summary>
    /// Gets the identifier of the active session, if the host is currently connected.
    /// </summary>
    public Guid? SessionId { get; private set; } = null;

    /// <summary>
    /// Connects the host to the specified session.
    /// </summary>
    /// <param name="sesh_id">The identifier of the session to join.</param>
    public void Connect(Guid sesh_id)
    {
        SessionId = sesh_id;
        Status = ConnectionStatus.CONNECTED;
    }

    /// <summary>
    /// Disconnects the host from its current session.
    /// </summary>
    public void Disconnect()
    {
        SessionId = null;
        Status = ConnectionStatus.DISCONNECTED;
    }

    /// <summary>
    /// Updates the display name of the host.
    /// </summary>
    /// <param name="name">The new display name.</param>
    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Host name cannot be null, empty, or whitespace.", nameof(name));

        Name = name.Trim();
    }

    /// <summary>
    /// Produces the host's next conversational turn for the specified recipient.
    /// </summary>
    /// <param name="dest_id">The identifier of the message recipient.</param>
    /// <param name="ct">A token that can be used to cancel the operation.</param>
    /// <returns>A <see cref="TurnResult"/> representing the host's next action.</returns>
    public abstract Task<TurnResult> ProduceTurnAsync(Guid dest_id, CancellationToken ct = default);

    /// <summary>
    /// Delivers an incoming message to the host for processing.
    /// </summary>
    /// <param name="msg">The message received from another host.</param>
    public abstract void ReceiveMessage(ChatMessage msg);
}
