namespace ST10467724_POE_ChatBot.Core;

/// <summary>
/// Stores lightweight conversational state that the chatbot reuses across turns.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ChatbotContext
{
    public string UserName { get; set; } = "Guest";
    public bool HasSentGreeting { get; set; }
    public string? LastUserMessage { get; set; }

    public void UpdateUserName(string newName)
    {
        if (!string.IsNullOrWhiteSpace(newName))
        {
            UserName = newName.Trim();
        }
    }
}
