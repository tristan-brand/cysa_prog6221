using ST10467724_POE_ChatBot.Core;

namespace ST10467724_POE_ChatBot.Ui.Presentation;

/// <summary>
/// Transforms domain chat messages into lightweight view models for transcript rendering.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ChatTranscriptPresenter(Guid botId, Guid userId)
{
    private readonly Guid _botId = botId;
    private readonly Guid _userId = userId;

    // Message ownership determines alignment and styling in the terminal transcript.
    public ChatMessageViewModel Present(ChatMessage message)
    {
        ChatMessageKind kind = message.SourceId switch
        {
            var id when id == _userId => ChatMessageKind.User,
            var id when id == _botId => ChatMessageKind.Bot,
            _ => ChatMessageKind.Unknown
        };

        return new ChatMessageViewModel(
            SenderName: message.SourceName,
            Body: message.Body,
            Kind: kind,
            AlignRight: kind == ChatMessageKind.User
        );
    }

    public IReadOnlyList<ChatMessageViewModel> PresentMany(IReadOnlyList<ChatMessage> messages)
    {
        return messages.Select(Present).ToList();
    }
}
