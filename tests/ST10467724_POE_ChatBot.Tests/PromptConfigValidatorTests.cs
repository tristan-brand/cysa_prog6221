using ST10467724_POE_ChatBot.Config.Models;
using ST10467724_POE_ChatBot.Config.Validation;
using Xunit;

namespace ST10467724_POE_ChatBot.Tests;

/// <summary>
/// Verifies prompt intent validation rules such as fallback presence, regex validity, and supported actions.
/// Reference package: xUnit.
/// </summary>
/// <author>Codex</author>
/// <moderator>Tristan Brand</moderator>
public sealed class PromptConfigValidatorTests
{
    private readonly PromptConfigValidator _validator = new();

    [Fact]
    public void Validate_Passes_ForValidConfig()
    {
        PromptConfig config = CreateValidPromptConfig();

        _validator.Validate(config);
    }

    [Fact]
    public void Validate_Throws_WhenFallbackMissing()
    {
        PromptConfig config = CreateValidPromptConfig();
        config.Intents.RemoveAll(i => i.Name == "Fallback");

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains("Fallback intent", ex.Message);
    }

    [Fact]
    public void Validate_Throws_OnDuplicateIntentNames()
    {
        PromptConfig config = CreateValidPromptConfig();
        config.Intents.Add(new PromptIntent
        {
            Name = "Greeting",
            Priority = 3,
            Patterns = ["^yo$"],
            Responses = ["Yo"]
        });

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains("Duplicate intent name", ex.Message);
    }

    [Fact]
    public void Validate_Throws_OnInvalidRegexPattern()
    {
        PromptConfig config = CreateValidPromptConfig();
        config.Intents[0].Patterns = ["[bad-regex"];

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains("invalid regex pattern", ex.Message);
    }

    [Fact]
    public void Validate_Throws_OnUnsupportedAction()
    {
        PromptConfig config = CreateValidPromptConfig();
        config.Intents[0].Responses.Clear();
        config.Intents[0].Action = "LaunchMissiles";

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains("unsupported action", ex.Message);
    }

    [Fact]
    public void Validate_Throws_WhenNonFallbackHasNoPatterns()
    {
        PromptConfig config = CreateValidPromptConfig();
        config.Intents[0].Patterns.Clear();

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains("patterns", ex.Message);
    }

    [Fact]
    public void Validate_Throws_WhenFallbackHasAction()
    {
        PromptConfig config = CreateValidPromptConfig();
        PromptIntent fallback = config.Intents.Single(i => i.Name == "Fallback");
        fallback.Action = "GetCurrentTime";

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => _validator.Validate(config));

        Assert.Contains("Fallback intent cannot define an action", ex.Message);
    }

    private static PromptConfig CreateValidPromptConfig()
    {
        return new PromptConfig
        {
            Intents =
            [
                new PromptIntent
                {
                    Name = "Greeting",
                    Priority = 1,
                    Patterns = ["^hi$", "^hello$"],
                    Responses = ["Hello there"]
                },
                new PromptIntent
                {
                    Name = "Clock",
                    Priority = 2,
                    Patterns = ["time"],
                    Responses = [],
                    Action = "GetCurrentTime"
                },
                new PromptIntent
                {
                    Name = "Fallback",
                    Priority = 99,
                    Patterns = [],
                    Responses = ["Sorry, I didn't get that."]
                }
            ]
        };
    }
}
