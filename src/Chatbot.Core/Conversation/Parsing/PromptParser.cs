using Chatbot.Core.Config.Models;
using Chatbot.Core.Conversation.Context;
using System.Text.RegularExpressions;
using Chatbot.Core.Conversation.Parsing.Tokenization;

namespace Chatbot.Core.Conversation.Parsing;

/// <summary>
/// Builds a prompt context by combining keyword tokenization, sentiment scoring, and conversation-flow detection.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class PromptParser(
    PromptTokenizer tokenizer, SentimentConfig sentimentConfig, ConversationFlowConfig conversationFlowConfig)
{
    private readonly SentimentConfig _sentimentConfig = sentimentConfig;
    private readonly ConversationFlowConfig _conversationFlowConfig = conversationFlowConfig;
    private readonly PromptTokenizer _tokenizer = tokenizer;

    /// <summary>
    /// Parses raw user input into response scores, sentiment scores, and conversation-flow flags.
    /// </summary>
    public PromptContext Parse(string userPrompt)
    {
        if (string.IsNullOrWhiteSpace(userPrompt))
            throw new ArgumentException("Prompt cannot be null, empty, or whitespace.", nameof(userPrompt));

        var context = new PromptContext();
        EvaluateKeywords(userPrompt, context);
        EvaluateSentiment(userPrompt, context, _sentimentConfig);
        EvaluateConversationalFlow(userPrompt, context, _conversationFlowConfig);

        return context;
    }

    public void EvaluateKeywords(string userPrompt, PromptContext context)
    {
        var tokens = _tokenizer.Tokenize(userPrompt);

        foreach (var token in tokens)
        {
            foreach (var link in token.Links)
            {
                if (!context.ResponseScores.ContainsKey(link.ResponseId))
                    context.ResponseScores[link.ResponseId] = 0;

                context.ResponseScores[link.ResponseId] += link.Weight;
            }
        }
    }

    public void EvaluateSentiment(string rawPrompt, PromptContext context, SentimentConfig config)
    {
        var normalizedPrompt = $" {Normalize(rawPrompt)} ";
        foreach (var sentiment in config.Sentiments)
        {
            // Padding the normalized prompt lets simple phrase checks behave like whole-word matches.
            var matched = sentiment.Phrases.Any(phrase =>
                normalizedPrompt.Contains($" {Normalize(phrase)} "));

            if (matched)
            {
                if (!context.SentimentScores.ContainsKey(sentiment.Name))
                    context.SentimentScores[sentiment.Name] = 0;
                context.SentimentScores[sentiment.Name] += sentiment.Weight;
            }
        }

    }

    public void EvaluateConversationalFlow(
        string rawPrompt,
        PromptContext context,
        ConversationFlowConfig config)
    {
        var normalizedPrompt = $" {Normalize(rawPrompt)} ";

        context.ConversationFlow.IsProblemDisclosure =
            ContainsAny(normalizedPrompt, config.ProblemDisclosurePhrases);

        context.ConversationFlow.IsHelpRequest =
            ContainsAny(normalizedPrompt, config.HelpRequestPhrases);

        context.ConversationFlow.IsAffirmative =
            ContainsAny(normalizedPrompt, config.AffirmativePhrases);

        context.ConversationFlow.IsNegative =
            ContainsAny(normalizedPrompt, config.NegativePhrases);

        context.ConversationFlow.IsFollowUp =
            ContainsAny(normalizedPrompt, config.FollowUpPhrases);

        context.ConversationFlow.IsMemorySummaryRequest =
            ContainsAny(normalizedPrompt, config.MemorySummaryPhrases);

        foreach (var pattern in config.MemoryExtractionPatterns)
        {
            // Capture group 1 is the configured memory value; the key decides where context stores it.
            var match = Regex.Match(
                rawPrompt,
                pattern.Pattern,
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            if (match.Success && match.Groups.Count > 1)
            {
                context.ConversationFlow.ExtractedMemory[pattern.Key] =
                    match.Groups[1].Value.Trim();
            }
        }
    }

    private static bool ContainsAny(string normalizedPrompt, IEnumerable<string> phrases)
    {
        return phrases.Any(phrase =>
            normalizedPrompt.Contains($" {Normalize(phrase)} "));
    }

    private static string Normalize(string value)
    {
        var lowered = value.ToLowerInvariant();
        var normalized = Regex.Replace(lowered, @"\W+", " ");
        return Regex.Replace(normalized, @"\s+", " ").Trim();
    }
}
