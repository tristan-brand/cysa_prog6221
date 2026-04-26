using ST10467724_POE_ChatBot.Config.Models;
namespace ST10467724_POE_ChatBot.Config.Validation;

/// <summary>
/// Validates terminal display dimensions and theme color settings before the UI is created.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class DisplayConfigValidator : IConfigValidator<DisplayConfig>
{
    public void Validate(DisplayConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(config.Theme);

        var valPos = ValidateHelpers.ValidatePositive;

        valPos(config.DefaultWindowWidth, nameof(config.DefaultWindowWidth));
        valPos(config.DefaultWindowHeight, nameof(config.DefaultWindowHeight));
        valPos(config.MinWindowWidth, nameof(config.MinWindowWidth));
        valPos(config.MinWindowHeight, nameof(config.MinWindowHeight));

        if (config.DefaultWindowWidth < config.MinWindowWidth)
            throw new InvalidOperationException("DefaultWindowWidth cannot be less than MinWindowWidth.");

        if (config.DefaultWindowHeight < config.MinWindowHeight)
            throw new InvalidOperationException("DefaultWindowHeight cannot be less than MinWindowHeight.");

        var valCol = ValidateHelpers.ValidateColor;

        foreach (var (value, name) in new[]
        {
            (config.Theme.PrimaryBorder, "Theme.PrimaryBorder"),
            (config.Theme.BotMessage, "Theme.BotMessage"),
            (config.Theme.UserMessage, "Theme.UserMessage"),
            (config.Theme.Timestamp, "Theme.Timestamp"),
            (config.Theme.Error, "Theme.Error"),
            (config.Theme.Accent, "Theme.Accent"),
            (config.Theme.Muted, "Theme.Muted")
        })
        {
            valCol(value, name);
        }
    }
}
