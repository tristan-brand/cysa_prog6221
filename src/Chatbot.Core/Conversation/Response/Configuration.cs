using Chatbot.Core.Config.Models;
using Chatbot.Core.Conversation.Context;
namespace Chatbot.Core.Conversation.Response;

/// <summary>
/// In-progress response refactor tone configuration helper excluded from the current release build.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class Configuration(SentimentConfig sentimentConfig)
{
    private readonly SentimentConfig sentimentConfig = sentimentConfig;
    public void ConfigureTone(Response response, PromptContext context)
    {
        var sentiment = context.GetMaxSentiment(sentimentConfig.MinimumScore);
        response.Tone = Tones.FromString(sentiment);
    }

}