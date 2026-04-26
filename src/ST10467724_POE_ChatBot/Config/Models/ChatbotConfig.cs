namespace ST10467724_POE_ChatBot.Config.Models;

/// <summary>
/// Represents the root chatbot configuration, including bot identity, messages, UI text, and startup content.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ChatbotConfig
{
    public BotConfig Bot { get; set; } = new();
    public MessagesConfig Messages { get; set; } = new();
    public UiTextConfig UiText { get; set; } = new();
    public StartUpDisplayConfig StartUpDisplay { get; set; } = new();
}

/// <summary>
/// Configures the optional startup screen shown before the chat session begins.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class StartUpDisplayConfig
{
    public bool Enabled { get; set; } = true;
    public List<string> AsciiArt { get; set; } = [];
    public string TipsHeader { get; set; } = string.Empty;
    public List<string> Tips { get; set; } = [];
}

/// <summary>
/// Stores the chatbot identity information presented to the user.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class BotConfig
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
}

/// <summary>
/// Contains the configured chatbot messages used for greetings, help, fallback, and farewell output.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class MessagesConfig
{
    public string OpeningGreeting { get; set; } = string.Empty;
    public string Introduction { get; set; } = string.Empty;
    public string HelpHeader { get; set; } = string.Empty;
    public List<string> HelpItems { get; set; } = [];
    public List<string> Fallback { get; set; } = [];
    public List<string> Farewell { get; set; } = [];
}

/// <summary>
/// Contains the configurable UI labels and status text shown in the chat window.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class UiTextConfig
{
    public string InputPromptLabel { get; set; } = string.Empty;
    public string InputSectionTitle { get; set; } = string.Empty;
    public string TypingLabel { get; set; } = string.Empty;
    public string EmptyChatText { get; set; } = string.Empty;
}
