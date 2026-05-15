namespace Chatbot.Core.Config.Models;

/// <summary>
/// Represents the root response configuration loaded from JSON response definitions.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ResponseConfig
{
    public SystemMessagesConfig SystemMessages { get; set; } = new();
    public List<ResponseDefinition> Responses { get; set; } = [];
}

/// <summary>
/// Contains general chatbot messages that are not tied to one topic response.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class SystemMessagesConfig
{
    public string OpeningGreeting { get; set; } = string.Empty;
    public string Introduction { get; set; } = string.Empty;
    public string HelpHeader { get; set; } = string.Empty;
    public List<string> HelpItems { get; set; } = [];
    public List<string> Fallback { get; set; } = [];
    public List<string> Farewell { get; set; } = [];
}

/// <summary>
/// Describes a reusable chatbot response with ranking, body text, and optional action follow-up metadata.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ResponseDefinition
{
    public string Id { get; set; } = string.Empty;
    public string Intent { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Header { get; set; } = string.Empty;
    public List<string> Body { get; set; } = [];
    public int Priority { get; set; }
    public bool RequiresActionOffer { get; set; }
    public string ActionPrompt { get; set; } = string.Empty;
    public string MemoryKey { get; set; } = string.Empty;
}
