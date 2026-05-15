using Chatbot.Core.Conversation.Engine;
using Chatbot.Avalonia.ViewModels;

namespace Chatbot.Avalonia.Presentation;

/// <summary>
/// Maps conversation messages into presentation-friendly view models.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ChatTranscriptPresenter(Guid botId, Guid userId)
{
    private readonly Guid _botId = botId;
    private readonly Guid _userId = userId;

    public ChatMessageViewModel Present(ChatMessage message)
    {
        bool isFromBot = message.SourceId == _botId;
        string senderName = message.SourceId == _userId ? "You" : message.SourceName;

        return new ChatMessageViewModel(
            SenderName: senderName,
            Body: message.Body,
            IsFromBot: isFromBot);
    }

    public IReadOnlyList<ChatMessageViewModel> PresentMany(IReadOnlyList<ChatMessage> messages)
        => messages.Select(Present).ToList();
}
