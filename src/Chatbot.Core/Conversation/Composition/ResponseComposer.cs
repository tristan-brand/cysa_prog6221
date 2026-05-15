using Chatbot.Core.Config.Models;
using Chatbot.Core.Conversation.Context;
using Chatbot.Core.Services;

namespace Chatbot.Core.Conversation.Composition;

/// <summary>
/// Composes the currently shipped chatbot response text from parsed prompt intent, sentiment, memory, and response configuration.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ResponseComposer(
    ResponseConfig responseConfig,
    SentimentConfig sentimentConfig,
    ToneConfig toneConfig,
    ConversationFlowConfig conversationFlowConfig,
    IRandomProvider randomProvider)
{

    private readonly ResponseConfig _responseConfig = responseConfig;
    private readonly ToneConfig _toneConfig = toneConfig;
    private readonly ConversationFlowConfig _conversationFlowConfig = conversationFlowConfig;
    private readonly IRandomProvider _randomProvider = randomProvider;
    private readonly SentimentConfig _sentimentConfig = sentimentConfig;

    /// <summary>
    /// Produces the user-facing response for a parsed prompt and updates conversation memory.
    /// </summary>
    public string ComposeResponse(PromptContext promptContext, ChatbotContext chatbotContext)
    {
        var sentiment = promptContext.GetMaxSentiment(_sentimentConfig.MinimumScore) ?? _sentimentConfig.DefaultSentiment;

        if (promptContext.ConversationFlow.IsMemorySummaryRequest)
            return ComposeMemorySummary(chatbotContext, sentiment);

        if (chatbotContext.AwaitingActionConsent)
        {
            if (promptContext.ConversationFlow.IsAffirmative)
            {
                return ComposeAcceptedActionResponse(sentiment, chatbotContext);
            }
            else if (promptContext.ConversationFlow.IsNegative)
            {
                return ComposeDeclinedActionResponse(sentiment, chatbotContext);
            }
        }

        var candidates = GetCandidates(promptContext);

        if (promptContext.ConversationFlow.IsAffirmative)
            ApplyFollowUpContext(candidates, chatbotContext);

        if (candidates.Count == 0)
        {
            if (promptContext.ConversationFlow.ExtractedMemory.Count > 0)
                return ComposeMemoryAcknowledgement(promptContext, chatbotContext, sentiment);

            return PickFallback();
        }

        var primary = candidates[0].Response;
        var secondary = PickSecondaryResponses(candidates, primary);

        var response = BuildResponseText(
            primary,
            secondary,
            sentiment,
            promptContext,
            chatbotContext);

        UpdateConversationMemory(primary, secondary, sentiment, chatbotContext);

        return response;
    }

    private string ComposeAcceptedActionResponse(string sentiment, ChatbotContext chatbotContext)
    {
        var response = _responseConfig.Responses.FirstOrDefault(r =>
            string.Equals(r.Id, chatbotContext.PendingResponseId, StringComparison.OrdinalIgnoreCase));

        if (response is null)
            return PickFallback();

        chatbotContext.AwaitingActionConsent = false;
        chatbotContext.PendingResponseId = null;
        chatbotContext.PendingActionPrompt = null;

        var heading = PickTemplate("ConsentAccepted", sentiment);
        var body = FormatBody(response);

        return string.Join(Environment.NewLine, new[]
            {
                heading,
                body
            }.Where(line => !string.IsNullOrWhiteSpace(line)));
    }

    private string ComposeDeclinedActionResponse(string sentiment, ChatbotContext chatbotContext)
    {
        chatbotContext.AwaitingActionConsent = false;
        chatbotContext.PendingResponseId = null;
        chatbotContext.PendingActionPrompt = null;

        return PickTemplate("ConsentDeclined", sentiment);
    }

    private void ApplyFollowUpContext(
    List<(ResponseDefinition Response, int Score)> candidates,
    ChatbotContext chatbotContext)
    {
        if (candidates.Count > 0)
            return;

        if (string.IsNullOrWhiteSpace(chatbotContext.LastResponseId))
            return;

        var lastResponse = _responseConfig.Responses.FirstOrDefault(r =>
            string.Equals(r.Id, chatbotContext.LastResponseId, StringComparison.OrdinalIgnoreCase));

        if (lastResponse is not null)
            candidates.Add((lastResponse, _conversationFlowConfig.PendingIssue.MinimumResponseScore));
    }

    private List<ResponseDefinition> PickSecondaryResponses(
    List<(ResponseDefinition Response, int Score)> candidates,
    ResponseDefinition primary)
    {
        if (!_conversationFlowConfig.CompositeResponse.Enabled)
            return [];

        var topScore = candidates[0].Score;

        // Composite responses are limited to strong near-ties so one broad prompt can cover related topics
        // without letting low-confidence matches dilute the primary answer.
        return candidates
            .Skip(1)
            .Where(candidate => candidate.Score >= _conversationFlowConfig.CompositeResponse.SecondaryResponseMinimumScore)
            .Where(candidate => topScore - candidate.Score <= _conversationFlowConfig.CompositeResponse.SecondaryWithinTopScore)
            .Take(Math.Max(0, _conversationFlowConfig.CompositeResponse.MaximumResponses - 1))
            .Select(candidate => candidate.Response)
            .ToList();
    }

    private string BuildResponseText(
    ResponseDefinition primary,
    List<ResponseDefinition> secondary,
    string sentiment,
    PromptContext promptContext,
    ChatbotContext chatbotContext)
    {
        var parts = new List<string>();

        // Problem disclosures intentionally pause before giving instructions so the user can consent
        // to action steps while the matching response is retained as pending context.
        if (promptContext.ConversationFlow.IsProblemDisclosure && primary.RequiresActionOffer)
        {
            var template = PickTemplate("ProblemAcknowledged", sentiment);
            parts.Add(ApplyTemplate(template, primary));

            chatbotContext.AwaitingActionConsent = true;
            chatbotContext.PendingResponseId = primary.Id;
            chatbotContext.PendingActionPrompt = primary.ActionPrompt;

            return string.Join(Environment.NewLine + Environment.NewLine, parts);
        }

        if (promptContext.ConversationFlow.IsFollowUp)
        {
            var template = PickTemplate("FollowUpActionSteps", sentiment);
            parts.Add(ApplyTemplate(template, primary));
        }
        else if (promptContext.ConversationFlow.IsHelpRequest)
        {
            parts.Add(PickTemplate("ActionSteps", sentiment));
        }
        else
        {
            parts.Add(PickOpener(sentiment) + primary.Header);
        }

        parts.Add(FormatBody(primary));

        foreach (var extra in secondary)
        {
            parts.Add(extra.Header + Environment.NewLine + FormatBody(extra));
        }

        if (primary.RequiresActionOffer && !promptContext.ConversationFlow.IsProblemDisclosure)
        {
            parts.Add(primary.ActionPrompt);

            // Store the selected response so a later "yes" can expand into the matching checklist.
            chatbotContext.AwaitingActionConsent = true;
            chatbotContext.PendingResponseId = primary.Id;
            chatbotContext.PendingActionPrompt = primary.ActionPrompt;
        }

        return string.Join(Environment.NewLine + Environment.NewLine, parts.Where(p => !string.IsNullOrWhiteSpace(p)));
    }

    private string PickFallback()
    {
        var fallbacks = _responseConfig.SystemMessages.Fallback;

        if (fallbacks.Count == 0)
            return "I'm not sure I understand.";

        return fallbacks[_randomProvider.Next(fallbacks.Count)];
    }

    private static string ComposeMemoryAcknowledgement(
        PromptContext promptContext,
        ChatbotContext chatbotContext,
        string sentiment)
    {
        chatbotContext.LastIntent = "MemoryUpdate";
        chatbotContext.LastResponseId = null;
        chatbotContext.LastTopic = "user information";
        chatbotContext.LastSentiment = sentiment;
        chatbotContext.LastResponseIds = [];

        if (promptContext.ConversationFlow.ExtractedMemory.TryGetValue("UserName", out string? userName) &&
            !string.IsNullOrWhiteSpace(userName))
        {
            string displayName = userName.Trim();
            chatbotContext.UpdateUserName(displayName);
            return $"Nice to meet you, {displayName}. I'll remember your name.";
        }

        if (promptContext.ConversationFlow.ExtractedMemory.TryGetValue("EmailProvider", out string? emailProvider) &&
            !string.IsNullOrWhiteSpace(emailProvider))
        {
            string provider = emailProvider.Trim();
            chatbotContext.UserFacts["EmailProvider"] = provider;
            return $"Thanks, I'll remember that you use {provider}.";
        }

        foreach (var item in promptContext.ConversationFlow.ExtractedMemory)
        {
            if (!string.IsNullOrWhiteSpace(item.Value))
            {
                // Regex-based memory extraction uses config keys, so store unknown keys as user facts.
                chatbotContext.UserFacts[item.Key] = item.Value.Trim();
            }
        }

        return "Thanks, I'll remember that.";
    }

    private static string ComposeMemorySummary(ChatbotContext chatbotContext, string sentiment)
    {
        var facts = new List<string>();
        string? previousLastTopic = chatbotContext.LastTopic;

        if (!string.IsNullOrWhiteSpace(chatbotContext.UserName) &&
            !chatbotContext.UserName.Equals("Guest", StringComparison.OrdinalIgnoreCase))
        {
            facts.Add($"- Your name is {chatbotContext.UserName}.");
        }

        foreach (var item in chatbotContext.UserFacts.OrderBy(item => item.Key))
        {
            if (!string.IsNullOrWhiteSpace(item.Value))
                facts.Add($"- {FormatMemoryKey(item.Key)}: {item.Value}.");
        }

        if (chatbotContext.MentionedTopics.Count > 0)
            facts.Add($"- We have talked about {FormatList(chatbotContext.MentionedTopics)}.");

        if (!string.IsNullOrWhiteSpace(previousLastTopic) &&
            !previousLastTopic.Equals("user information", StringComparison.OrdinalIgnoreCase))
        {
            facts.Add($"- The most recent topic I tracked was {previousLastTopic}.");
        }

        chatbotContext.LastIntent = "MemorySummary";
        chatbotContext.LastResponseId = null;
        chatbotContext.LastTopic = "user information";
        chatbotContext.LastSentiment = sentiment;
        chatbotContext.LastResponseIds = [];

        if (facts.Count == 0)
            return "I don't know much about you yet. You can tell me things like your name or what cyber safety issue you are dealing with.";

        return "Here is what I remember about you:" + Environment.NewLine + string.Join(Environment.NewLine, facts);
    }

    private static void UpdateConversationMemory(
    ResponseDefinition primary,
    List<ResponseDefinition> secondary,
    string sentiment,
    ChatbotContext chatbotContext)
    {
        chatbotContext.LastIntent = primary.Intent;
        chatbotContext.LastResponseId = primary.Id;
        chatbotContext.LastTopic = primary.Title;
        chatbotContext.LastSentiment = sentiment;

        chatbotContext.LastResponseIds = new[] { primary.Id }
            .Concat(secondary.Select(r => r.Id))
            .ToList();

        if (!chatbotContext.MentionedTopics.Contains(primary.Title))
            chatbotContext.MentionedTopics.Add(primary.Title);
    }


    private string PickTemplate(string templateName, string sentiment)
    {
        if (_toneConfig.Templates.TryGetValue(templateName, out var sentimentTemplates) &&
            sentimentTemplates.TryGetValue(sentiment, out var templates) &&
            templates.Count > 0)
        {
            return templates[_randomProvider.Next(templates.Count)];
        }

        if (_toneConfig.Templates.TryGetValue(templateName, out sentimentTemplates) &&
            sentimentTemplates.TryGetValue(_toneConfig.DefaultTone, out templates) &&
            templates.Count > 0)
        {
            return templates[_randomProvider.Next(templates.Count)];
        }

        return string.Empty;
    }

    private string PickOpener(string sentiment)
    {
        if (_toneConfig.ToneOpeners.TryGetValue(sentiment, out var openers) &&
            openers.Count > 0)
        {
            return openers[_randomProvider.Next(openers.Count)];
        }

        if (_toneConfig.ToneOpeners.TryGetValue(_toneConfig.DefaultTone, out openers) &&
            openers.Count > 0)
        {
            return openers[_randomProvider.Next(openers.Count)];
        }

        return string.Empty;
    }

    private static string ApplyTemplate(string template, ResponseDefinition response)
    {
        return template
            .Replace("{title}", response.Title, StringComparison.OrdinalIgnoreCase)
            .Replace("{actionPrompt}", response.ActionPrompt, StringComparison.OrdinalIgnoreCase);
    }

    private static string FormatBody(ResponseDefinition response)
    {
        return string.Join(Environment.NewLine, response.Body.Select(line => $"- {line}"));
    }

    private static string FormatMemoryKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return "Information";

        var words = new List<string>();
        var current = new List<char>();

        foreach (char character in key)
        {
            if ((character == '_' || character == '-') && current.Count > 0)
            {
                words.Add(new string(current.ToArray()));
                current.Clear();
                continue;
            }

            if (char.IsUpper(character) && current.Count > 0)
            {
                words.Add(new string(current.ToArray()));
                current.Clear();
            }

            current.Add(character);
        }

        if (current.Count > 0)
            words.Add(new string(current.ToArray()));

        return string.Join(" ", words.Select(word =>
            char.ToUpperInvariant(word[0]) + word[1..].ToLowerInvariant()));
    }

    private static string FormatList(IReadOnlyList<string> items)
    {
        var values = items
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return values.Count switch
        {
            0 => string.Empty,
            1 => values[0],
            2 => $"{values[0]} and {values[1]}",
            _ => string.Join(", ", values.Take(values.Count - 1)) + $", and {values[^1]}"
        };
    }

    private List<(ResponseDefinition Response, int Score)> GetCandidates(PromptContext promptContext)
    {
        // The parser scores response ids only; composition resolves those ids back to configured responses
        // and uses response priority as the deterministic tiebreaker.
        return promptContext.ResponseScores
            .Select(score =>
            {
                var response = _responseConfig.Responses.FirstOrDefault(r =>
                    string.Equals(r.Id, score.Key, StringComparison.OrdinalIgnoreCase));

                return response is null
                    ? default
                    : (Response: response, Score: score.Value);
            })
            .Where(candidate => candidate.Response is not null)
            .OrderByDescending(candidate => candidate.Score)
            .ThenBy(candidate => candidate.Response.Priority)
            .ToList();
    }
}
