namespace ST10467724_POE_ChatBot.Config.Models;

/// <summary>
/// Describes a single intent rule with its matching patterns, responses, and optional action.
/// </summary>
/// <author>Tristan Brand</author>
public class PromptIntent
{
    public string Name { get; set; } = string.Empty;
    public int Priority { get; set; } = int.MaxValue;
    public List<string> Patterns { get; set; } = [];
    public List<string> Responses { get; set; } = [];
    public string? Action { get; set; } // optional
}
