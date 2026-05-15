using Chatbot.Core.Config.Models;

namespace Chatbot.Core.Config.Validation;

/// <summary>
/// Validates chatbot identity, message, and startup display settings before the application starts.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ChatbotConfigValidator : IConfigValidator<ChatbotConfig>
{
    // Startup content is only required when the startup screen is enabled.
    public void Validate(ChatbotConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(config.Bot);
        ArgumentNullException.ThrowIfNull(config.UiText);
        ArgumentNullException.ThrowIfNull(config.StartUpDisplay);

        var valStr = ValidateHelpers.ValidateString;
        valStr(config.Bot.Name, nameof(config.Bot.Name));
        valStr(config.Bot.Version, nameof(config.Bot.Version));
        valStr(config.Bot.Purpose, nameof(config.Bot.Purpose));

        valStr(config.UiText.InputPromptLabel, nameof(config.UiText.InputPromptLabel));
        valStr(config.UiText.InputSectionTitle, nameof(config.UiText.InputSectionTitle));
        valStr(config.UiText.TypingLabel, nameof(config.UiText.TypingLabel));
        valStr(config.UiText.EmptyChatText, nameof(config.UiText.EmptyChatText));

        if (!config.StartUpDisplay.Enabled)
        {
            return;
        }

        var valLst = ValidateHelpers.ValidateList;
        valLst(config.StartUpDisplay.AsciiArt, nameof(config.StartUpDisplay.AsciiArt));
        foreach (var line in config.StartUpDisplay.AsciiArt)
        {
            valStr(line, "StartUpDisplay.AsciiArt");
        }

        valStr(config.StartUpDisplay.TipsHeader, nameof(config.StartUpDisplay.TipsHeader));

        valLst(config.StartUpDisplay.Tips, nameof(config.StartUpDisplay.Tips));
        foreach (var tip in config.StartUpDisplay.Tips)
        {
            valStr(tip, "StartUpDisplay.Tips");
        }
    }
}
