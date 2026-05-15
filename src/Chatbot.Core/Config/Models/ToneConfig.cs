namespace Chatbot.Core.Config.Models;

/// <summary>
/// Represents tone-specific openers and message templates used when composing responses.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ToneConfig
{
    public string DefaultTone { get; set; } = string.Empty;
    public Dictionary<string, List<string>> ToneOpeners { get; set; } = [];
    public Dictionary<string, Dictionary<string, List<string>>> Templates { get; set; } = [];
}
