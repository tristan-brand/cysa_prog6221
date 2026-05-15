using Chatbot.Core.Contracts;
using Chatbot.Core.Config.Models;
using Chatbot.Core.Conversation.Context;
using Chatbot.Core.Conversation.Parsing;
using Chatbot.Core.Conversation.Composition;

namespace Chatbot.Core.Conversation.Engine;

/// <summary>
/// Represents the automated conversation participant for a chat session.
/// The chatbot uses configured prompt-matching rules to prepare its next response.
/// </summary>
/// <author>Tristan Brand</author>
public class Bot(
    ChatbotConfig config,
    ResponseConfig responseConfig,
    PromptParser parser,
    ResponseComposer composer,
    ChatbotContext chatbotContext) : Host(config.Bot.Name)
{
    private readonly ChatbotConfig _config = config ?? throw new ArgumentNullException(nameof(config));
    private readonly ResponseConfig _responseConfig = responseConfig ?? throw new ArgumentNullException(nameof(responseConfig));
    private readonly PromptParser _parser = parser ?? throw new ArgumentNullException(nameof(parser));
    private readonly ResponseComposer _composer = composer ?? throw new ArgumentNullException(nameof(composer));
    private readonly ChatbotContext _chatbotContext = chatbotContext ?? throw new ArgumentNullException(nameof(chatbotContext));
    private string? _pendingResponse;

    private string BuildGreeting()
    {
        string userName = _chatbotContext.UserName.Equals("Guest", StringComparison.OrdinalIgnoreCase)
            ? string.Empty
            : _chatbotContext.UserName;

        return _responseConfig.SystemMessages.OpeningGreeting.Replace("[username]", userName, StringComparison.OrdinalIgnoreCase);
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

        if (!_chatbotContext.HasSentGreeting)
        {
            _chatbotContext.HasSentGreeting = true;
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

        _chatbotContext.LastUserMessage = msg.Body;

        var promptContext = _parser.Parse(msg.Body);
        _chatbotContext.Sync(promptContext.ConversationFlow.ExtractedMemory);
        _pendingResponse = _composer.ComposeResponse(promptContext, _chatbotContext);
    }
}
