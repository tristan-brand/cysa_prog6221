namespace Chatbot.Core.Conversation.Context;

/// <summary>
/// Supports the chatbot application runtime.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ConversationContext
{
    public bool IsProblemDisclosure { get; set; }
    public bool IsHelpRequest { get; set; }
    public bool IsAffirmative { get; set; }
    public bool IsNegative { get; set; }
    public bool IsFollowUp { get; set; }
    public bool IsMemorySummaryRequest { get; set; }

    public Dictionary<string, string> ExtractedMemory { get; set; } = [];
}
