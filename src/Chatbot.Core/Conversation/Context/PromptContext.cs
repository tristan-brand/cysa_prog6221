namespace Chatbot.Core.Conversation.Context;

/// <summary>
/// Supports the chatbot application runtime.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class PromptContext
{
    public Dictionary<string, int> ResponseScores { get; set; } = [];
    public Dictionary<string, int> SentimentScores { get; set; } = [];
    public ConversationContext ConversationFlow { get; set; } = new();

    public string? GetMaxSentiment(int threshold)
    {

        if (SentimentScores.Count == 0)
            return null;


        var maxSentiment = SentimentScores.Aggregate((l, r) => l.Value >= r.Value ? l : r);
        if (maxSentiment.Value < threshold)
            return null;
        return maxSentiment.Key;
    }

}