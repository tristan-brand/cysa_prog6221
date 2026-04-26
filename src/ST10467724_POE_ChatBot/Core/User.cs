using ST10467724_POE_ChatBot.Input;
using ST10467724_POE_ChatBot.Contracts;

namespace ST10467724_POE_ChatBot.Core;

/// <summary>
/// Represents a human conversation participant that produces turns from an input source.
/// </summary>
/// <author>Tristan Brand</author>
public class User(string name, IUserInputSource input) : Host(name)
{
    private readonly IUserInputSource _input = input;

    /// <summary>
    /// Produces the user's next conversational turn by reading from the configured input source.
    /// </summary>
    /// <param name="dest_id">The identifier of the host that should receive the message.</param>
    /// <param name="ct">A token that can be used to cancel the operation.</param>
    /// <returns>
    /// A <see cref="TurnResult"/> describing whether the user is sending a message
    /// or requesting the session to terminate.
    /// </returns>
    public async override Task<TurnResult> ProduceTurnAsync(Guid dest_id, CancellationToken ct = default)
    {
        string input = (await _input.ReadInputAsync(ct))?.Trim() ?? "";

        if (input.Equals("/exit", StringComparison.OrdinalIgnoreCase))
            return new TurnResult(TurnAction.TerminateSession);

        var msg = new ChatMessage(input, Id, Name, dest_id);
        return new TurnResult(TurnAction.SendMessage, msg);
    }

    /// <summary>
    /// Receives a message delivered to the user.
    /// </summary>
    /// <param name="msg">The incoming message.</param>
    public override void ReceiveMessage(ChatMessage msg)
    {
        // TODO: Future implement for GUI Display
        return;
    }
}
