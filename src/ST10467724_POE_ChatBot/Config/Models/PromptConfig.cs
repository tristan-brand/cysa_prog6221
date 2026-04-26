namespace ST10467724_POE_ChatBot.Config.Models;

/// <summary>
/// Represents the root prompt configuration loaded from JSON intent definitions.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class PromptConfig
{
    public List<PromptIntent> Intents { get; set; } = [];
}
