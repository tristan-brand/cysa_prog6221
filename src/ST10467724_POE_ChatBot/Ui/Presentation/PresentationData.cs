namespace ST10467724_POE_ChatBot.Ui.Presentation;

/// <summary>
/// Identifies the visual role a message should use in the transcript.
/// </summary>
/// <author>Tristan Brand</author>
public enum ChatMessageKind
{
    Unknown,
    User,
    Bot
}

/// <summary>
/// Carries presentation-ready transcript data for a single chat message.
/// </summary>
/// <param name="SenderName">The label shown on the message card.</param>
/// <param name="Body">The message body to render.</param>
/// <param name="Kind">The styling category for the message.</param>
/// <param name="AlignRight">Indicates whether the message should align to the right edge.</param>
/// <author>Tristan Brand</author>
public sealed record ChatMessageViewModel(
    string SenderName,
    string Body,
    ChatMessageKind Kind,
    bool AlignRight
);

/// <summary>
/// Captures the user's choice on the startup screen and the name entered there.
/// </summary>
/// <param name="ContinueChat">Indicates whether the user chose to continue into the chat session.</param>
/// <param name="UserName">The startup-screen user name value.</param>
/// <author>Tristan Brand</author>
public sealed record StartupScreenResult(
    bool ContinueChat,
    string UserName
);
