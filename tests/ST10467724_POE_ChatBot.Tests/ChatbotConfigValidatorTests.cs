using ST10467724_POE_ChatBot.Config.Models;
using ST10467724_POE_ChatBot.Config.Validation;
using Xunit;

namespace ST10467724_POE_ChatBot.Tests;

/// <summary>
/// Covers the main validation rules enforced by <see cref="ChatbotConfigValidator"/>.
/// Reference package: xUnit.
/// </summary>
/// <author>Codex</author>
/// <moderator>Tristan Brand</moderator>
public sealed class ChatbotConfigValidatorTests
{
    private readonly ChatbotConfigValidator _validator = new();

    [Fact]
    public void Validate_Passes_ForValidConfig()
    {
        _validator.Validate(CreateValidConfig());
    }

    [Fact]
    public void Validate_Throws_OnBlankBotName()
    {
        ChatbotConfig config = CreateValidConfig();
        config.Bot.Name = " ";

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains(nameof(config.Bot.Name), ex.Message);
    }

    [Fact]
    public void Validate_Throws_OnEmptyHelpItems()
    {
        ChatbotConfig config = CreateValidConfig();
        config.Messages.HelpItems.Clear();

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains(nameof(config.Messages.HelpItems), ex.Message);
    }

    [Fact]
    public void Validate_Throws_OnWhitespaceFarewellItem()
    {
        ChatbotConfig config = CreateValidConfig();
        config.Messages.Farewell[0] = " ";

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains("Farewell", ex.Message);
    }

    private static ChatbotConfig CreateValidConfig()
    {
        return new ChatbotConfig
        {
            Bot = new BotConfig
            {
                Name = "CyberBot",
                Version = "1.0",
                Purpose = "Help users"
            },
            Messages = new MessagesConfig
            {
                OpeningGreeting = "Hello",
                Introduction = "Intro",
                HelpHeader = "Help",
                HelpItems = ["Ask a question"],
                Fallback = ["Sorry"],
                Farewell = ["Bye"]
            },
            UiText = new UiTextConfig
            {
                InputPromptLabel = "You:",
                InputSectionTitle = "Your turn",
                TypingLabel = "Typing",
                EmptyChatText = "Start chatting..."
            },
            StartUpDisplay = new StartUpDisplayConfig
            {
                Enabled = true,
                AsciiArt = ["CYSA"],
                TipsHeader = "Quick Start",
                Tips = ["Press Enter to begin."]
            }
        };
    }
}
