namespace ST10467724_POE_ChatBot.Config.Models;

/// <summary>
/// Holds terminal window sizing and theme values used by the chat interface.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class DisplayConfig
{
    public int DefaultWindowWidth { get; set; }
    public int DefaultWindowHeight { get; set; }
    public int MinWindowWidth { get; set; }
    public int MinWindowHeight { get; set; }
    public ThemeConfig Theme { get; set; } = new();
}

/// <summary>
/// Stores the configured terminal theme colors used by the chat window.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ThemeConfig
{
    public string PrimaryBorder { get; set; } = string.Empty;
    public string BotMessage { get; set; } = string.Empty;
    public string UserMessage { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;
    public string Accent { get; set; } = string.Empty;
    public string Muted { get; set; } = string.Empty;
}
