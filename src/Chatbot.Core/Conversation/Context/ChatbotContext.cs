namespace Chatbot.Core.Conversation.Context;

/// <summary>
/// Stores lightweight conversational state that the chatbot reuses across turns.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ChatbotContext
{
    public string UserName { get; set; } = "Guest";
    public string? LastUserMessage { get; set; }
    public string? LastIntent { get; set; }
    public string? LastResponseId { get; set; }
    public string? PendingResponseId { get; set; }
    public string? LastTopic { get; set; }
    public string? LastSentiment { get; set; }
    public string? PendingActionPrompt { get; set; }
    public int PendingIssueTurnsRemaining { get; set; }
    public int TurnsSincePendingIssue { get; set; }
    public bool AwaitingActionConsent { get; set; }
    public List<string> LastResponseIds { get; set; } = [];
    public Dictionary<string, string> UserFacts { get; set; } = [];
    public List<string> MentionedTopics { get; set; } = [];


    public bool HasSentGreeting { get; set; }

    public void UpdateUserName(string newName)
    {
        if (!string.IsNullOrWhiteSpace(newName))
        {
            UserName = newName.Trim();
        }
    }

    public void Sync(Dictionary<string, string> extractedMemory)
    {
        foreach (var item in extractedMemory)
        {
            if (string.Equals(item.Key, "userName", StringComparison.OrdinalIgnoreCase))
            {
                UpdateUserName(item.Value);
                continue;
            }
            else
            {
                UserFacts[item.Key] = item.Value;
            }
        }
    }
}