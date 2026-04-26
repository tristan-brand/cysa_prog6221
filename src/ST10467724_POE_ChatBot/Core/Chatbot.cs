using ST10467724_POE_ChatBot.Contracts;
using ST10467724_POE_ChatBot.Config.Models;

namespace ST10467724_POE_ChatBot.Core;

/// <summary>
/// Represents the automated conversation participant for a chat session.
/// The chatbot uses configured prompt-matching rules to prepare its next response.
/// </summary>
/// <author>Tristan Brand</author>
public class Chatbot(ChatbotConfig config, PromptMatcher matcher, ChatbotContext context) : Host(config.Bot.Name)
{
    private readonly ChatbotConfig _config = config ?? throw new ArgumentNullException(nameof(config));
    private readonly PromptMatcher _matcher = matcher ?? throw new ArgumentNullException(nameof(matcher));
    private readonly ChatbotContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private string? _pendingResponse;

    private string BuildGreeting()
    {
        string userName = _context.UserName.Equals("Guest", StringComparison.OrdinalIgnoreCase)
            ? string.Empty
            : _context.UserName;

        return _config.Messages.OpeningGreeting.Replace("[username]", userName, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Produces the chatbot's next turn for the specified destination host.
    /// </summary>
    /// <param name="dest_id">The identifier of the host that should receive the next message.</param>
    /// <param name="ct">A token that can be used to cancel the operation.</param>
    /// <returns>
    /// A <see cref="TurnResult"/> describing whether the chatbot is sending a message
    /// or requesting the session to terminate.
    /// </returns>
    public override Task<TurnResult> ProduceTurnAsync(Guid dest_id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        if (!_context.HasSentGreeting)
        {
            _context.HasSentGreeting = true;
            return Task.FromResult(new TurnResult(
                TurnAction.SendMessage,
                new ChatMessage(BuildGreeting(), Id, Name, dest_id)));
        }

        var response = _pendingResponse ?? "I didn't receive a message to respond to.";
        _pendingResponse = null;

        if (response.Equals("/exit", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(new TurnResult(TurnAction.TerminateSession));

        var outMsg = new ChatMessage(response, Id, Name, dest_id);
        return Task.FromResult(new TurnResult(TurnAction.SendMessage, outMsg));
    }

    /// <summary>
    /// Receives a message from another host and prepares the chatbot's next response.
    /// </summary>
    /// <param name="msg">The incoming message to process.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="msg"/> is <see langword="null"/>.</exception>
    public override void ReceiveMessage(ChatMessage msg)
    {
        ArgumentNullException.ThrowIfNull(msg);
        _pendingResponse = _matcher.MatchResponse(msg.Body);
    }
}
