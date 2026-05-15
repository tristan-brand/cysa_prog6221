namespace Chatbot.Core.Config.Models;

/// <summary>
/// Stores named configuration file paths bound from application settings.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class PathsOptions
{
    public Dictionary<string, string> ConfigFiles { get; set; } = [];
}

/// <summary>
/// Represents a named configuration file entry.
/// </summary>
/// <param name="Name">The logical configuration name.</param>
/// <param name="Path">The file path associated with the configuration.</param>
/// <author>Tristan Brand</author>
public sealed record ConfigFile(string Name, string Path);

/// <summary>
/// Defines the canonical configuration names used throughout startup and validation.
/// </summary>
/// <author>Tristan Brand</author>
public static class ConfigNames
{
    public const string ChatbotConfig = "ChatbotConfig";
    public const string DisplayConfig = "DisplayConfig";
    public const string ResponseConfig = "ResponseConfig";
    public const string KeywordConfig = "KeywordConfig";
    public const string SentimentConfig = "SentimentConfig";
    public const string ToneConfig = "ToneConfig";
    public const string ConversationFlowConfig = "ConversationFlowConfig";
}
