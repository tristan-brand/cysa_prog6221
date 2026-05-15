namespace Chatbot.Core.Config.Models;

/// <summary>
/// Represents the root keyword configuration used to connect user terms to response definitions.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class KeywordConfig
{
    public List<KeywordDefinition> Keywords { get; set; } = [];
}

/// <summary>
/// Describes a keyword, its aliases, category, matching role, and weighted response links.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class KeywordDefinition
{
    public string Text { get; set; } = string.Empty;
    public List<string> Aliases { get; set; } = [];
    public string Category { get; set; } = string.Empty;
    public List<KeywordResponseLink> Links { get; set; } = [];
    public string MatchRole { get; set; } = string.Empty;
}

/// <summary>
/// Stores a weighted link from a keyword to a configured response.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class KeywordResponseLink
{
    public string ResponseId { get; set; } = string.Empty;
    public int Weight { get; set; }
}
