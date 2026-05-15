namespace Chatbot.Avalonia.ViewModels;

/// <summary>
/// Carries chat message view model data across chatbot layers.
/// </summary>
/// <author>Tristan Brand</author>
public sealed record ChatMessageViewModel(
    string SenderName,
    string Body,
    bool IsFromBot
)
{
    public string Initials => IsFromBot ? "CS" : "YO";

    public string BubbleBackground => IsFromBot ? "#FFFFFF" : "#0F766E";

    public string BubbleForeground => IsFromBot ? "#18212F" : "#FFFFFF";

    public string MetaForeground => IsFromBot ? "#64748B" : "#DDF7F3";
}
