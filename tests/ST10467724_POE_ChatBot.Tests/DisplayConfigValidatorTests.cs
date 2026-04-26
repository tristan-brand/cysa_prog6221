using ST10467724_POE_ChatBot.Config.Models;
using ST10467724_POE_ChatBot.Config.Validation;
using Xunit;

namespace ST10467724_POE_ChatBot.Tests;

/// <summary>
/// Verifies the display configuration validator catches invalid sizing and theme values.
/// Reference package: xUnit.
/// </summary>
/// <author>Codex</author>
/// <moderator>Tristan Brand</moderator>
public sealed class DisplayConfigValidatorTests
{
    private readonly DisplayConfigValidator _validator = new();

    [Fact]
    public void Validate_Passes_ForValidConfig()
    {
        _validator.Validate(CreateValidConfig());
    }

    [Fact]
    public void Validate_Throws_OnNonPositiveWidth()
    {
        DisplayConfig config = CreateValidConfig();
        config.DefaultWindowWidth = 0;

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains(nameof(config.DefaultWindowWidth), ex.Message);
    }

    [Fact]
    public void Validate_Throws_WhenDefaultWidthLessThanMinWidth()
    {
        DisplayConfig config = CreateValidConfig();
        config.DefaultWindowWidth = 20;
        config.MinWindowWidth = 40;

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains("DefaultWindowWidth cannot be less than MinWindowWidth", ex.Message);
    }

    [Fact]
    public void Validate_Throws_OnInvalidHexColor()
    {
        DisplayConfig config = CreateValidConfig();
        config.Theme.Accent = "not-a-color";

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains("Theme.Accent", ex.Message);
    }

    private static DisplayConfig CreateValidConfig()
    {
        return new DisplayConfig
        {
            DefaultWindowWidth = 70,
            DefaultWindowHeight = 20,
            MinWindowWidth = 40,
            MinWindowHeight = 10,
            Theme = new ThemeConfig
            {
                PrimaryBorder = "#5FAFAF",
                BotMessage = "#0000AF",
                UserMessage = "#D7AF00",
                Timestamp = "#875FD7",
                Error = "#AF0000",
                Accent = "#00FFFF",
                Muted = "#585858"
            }
        };
    }
}
