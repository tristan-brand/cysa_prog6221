namespace Chatbot.Core.Config.Models;

/// <summary>
/// Represents the root sentiment configuration used to detect tone cues in user input.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class SentimentConfig
{
    public string DefaultSentiment { get; set; } = string.Empty;
    public int MinimumScore { get; set; }
    public List<SentimentDefinition> Sentiments { get; set; } = [];
}

/// <summary>
/// Describes a sentiment label, scoring weight, and phrases that indicate the sentiment.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class SentimentDefinition
{
    public string Name { get; set; } = string.Empty;
    public int Weight { get; set; }
    public List<string> Phrases { get; set; } = [];
}
