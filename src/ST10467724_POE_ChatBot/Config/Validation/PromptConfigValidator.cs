using ST10467724_POE_ChatBot.Config.Models;
namespace ST10467724_POE_ChatBot.Config.Validation;

/// <summary>
/// Validates prompt intents, regex patterns, fallback behavior, and supported intent actions.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class PromptConfigValidator : IConfigValidator<PromptConfig>
{
    public void Validate(PromptConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        var valStr = ValidateHelpers.ValidateString;
        var valLst = ValidateHelpers.ValidateList;
        var valPat = ValidateHelpers.ValidatePattern;
        var valAct = ValidateHelpers.ValidateSupportedAction;

        ValidateHelpers.ValidateCollectionNotEmpty(config.Intents, nameof(config.Intents));

        bool fallbackFound = false;
        HashSet<string> intentNames = new(StringComparer.OrdinalIgnoreCase);

        foreach (var intent in config.Intents)
        {
            ArgumentNullException.ThrowIfNull(intent);

            valStr(intent.Name, nameof(intent.Name));

            if (!intentNames.Add(intent.Name))
                throw new InvalidOperationException($"Duplicate intent name found: '{intent.Name}'.");

            if (intent.Priority <= 0)
                throw new InvalidOperationException(
                    $"Intent '{intent.Name}' must have a positive priority.");

            bool isFallback = string.Equals(intent.Name, "Fallback", StringComparison.OrdinalIgnoreCase);

            if (isFallback)
            {
                fallbackFound = true;
                valLst(intent.Responses, $"Intent '{intent.Name}' responses");

                foreach (var response in intent.Responses)
                {
                    valStr(response, $"Intent '{intent.Name}' response");
                }

                if (intent.Patterns.Count > 0)
                {
                    foreach (var pattern in intent.Patterns)
                    {
                        valStr(pattern, $"Intent '{intent.Name}' pattern");
                        valPat(pattern, intent.Name);
                    }
                }

                if (!string.IsNullOrWhiteSpace(intent.Action))
                    throw new InvalidOperationException("Fallback intent cannot define an action.");

                continue;
            }

            valLst(intent.Patterns, $"Intent '{intent.Name}' patterns");

            foreach (var pattern in intent.Patterns)
            {
                valStr(pattern, $"Intent '{intent.Name}' pattern");
                valPat(pattern, intent.Name);
            }

            bool hasAction = !string.IsNullOrWhiteSpace(intent.Action);
            bool hasResponses = intent.Responses.Count > 0;

            if (!hasAction && !hasResponses)
            {
                throw new InvalidOperationException(
                    $"Intent '{intent.Name}' must define at least one response or a supported action.");
            }

            if (hasAction)
            {
                valAct(intent.Action!, intent.Name);
            }

            foreach (var response in intent.Responses)
            {
                valStr(response, $"Intent '{intent.Name}' response");
            }
        }

        if (!fallbackFound)
            throw new InvalidOperationException("Prompt config must contain a Fallback intent.");
    }
}
