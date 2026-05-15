using System.Windows;
using System.Windows.Media;

namespace Chatbot.Wpf.ViewModels;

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

    public Brush AvatarBackground => Brush(IsFromBot ? "#E6F5F2" : "#0F766E");

    public Brush AvatarForeground => Brush(IsFromBot ? "#0F766E" : "#FFFFFF");

    public HorizontalAlignment BubbleAlignment => IsFromBot ? HorizontalAlignment.Left : HorizontalAlignment.Right;

    public Brush BubbleBackground => Brush(IsFromBot ? "#FFFFFF" : "#0F766E");

    public Brush BubbleForeground => Brush(IsFromBot ? "#18212F" : "#FFFFFF");

    public Brush MetaForeground => Brush(IsFromBot ? "#64748B" : "#DDF7F3");

    private static Brush Brush(string hex)
        => (Brush)new BrushConverter().ConvertFromString(hex)!;
}
