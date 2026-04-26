using System.Text.RegularExpressions;
using ST10467724_POE_ChatBot.Config.Models;
using ST10467724_POE_ChatBot.Services;
namespace ST10467724_POE_ChatBot.Core;

/// <summary>
/// Matches user prompts against configured intents and returns the chatbot response or action result.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class PromptMatcher
{
    private readonly PromptConfig _config;
    private readonly ChatbotConfig _chatbotConfig;
    private readonly IClock _clock;
    private readonly IRandomProvider _random;

    public PromptMatcher(
        PromptConfig config,
        ChatbotConfig chatbotConfig,
        IClock clock,
        IRandomProvider random)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
        _chatbotConfig = chatbotConfig ?? throw new ArgumentNullException(nameof(chatbotConfig));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public string MatchResponse(string userPrompt)
    {
        if (string.IsNullOrWhiteSpace(userPrompt))
            throw new ArgumentException("Prompt cannot be null, empty, or whitespace.", nameof(userPrompt));

        var ordered = _config.Intents.OrderBy(i => i.Priority);

        foreach (var intent in ordered)
        {
            // Pattern-less intents, such as the fallback intent, are handled after the main pass.
            if (intent.Patterns.Count == 0)
                continue;

            if (intent.Patterns.Any(p => Regex.IsMatch(userPrompt, p, RegexOptions.IgnoreCase)))
            {
                switch (intent.Action)
                {
                    case "GetCurrentTime": return $"Currrent time: {_clock.Now:HH:mm}";
                    case "GetHelp": return BuildHelpResponse();
                }

                if (intent.Responses.Count > 0)
                    return intent.Responses[_random.Next(intent.Responses.Count)];

                return "I matched that intent, but it has no response configured.";
            }
        }

        // The fallback intent is resolved explicitly so it does not compete with pattern-based matches.
        var fallback = _config.Intents.FirstOrDefault(i =>
            string.Equals(i.Name, "Fallback", StringComparison.OrdinalIgnoreCase));

        if (fallback?.Responses?.Count > 0)
            return fallback.Responses[_random.Next(fallback.Responses.Count)];

        return "I'm not sure I understand.";
    }

    private string BuildHelpResponse()
    {
        IEnumerable<string> lines = _chatbotConfig.Messages.HelpItems
            .Select(item => $"- {item}");

        return string.Join(
            Environment.NewLine,
            new[] { _chatbotConfig.Messages.HelpHeader }.Concat(lines));
    }
}
