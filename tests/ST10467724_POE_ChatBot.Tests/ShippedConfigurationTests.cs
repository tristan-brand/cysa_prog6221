using ST10467724_POE_ChatBot.Config.Loading;
using ST10467724_POE_ChatBot.Config.Models;
using ST10467724_POE_ChatBot.Config.Validation;
using Xunit;

namespace ST10467724_POE_ChatBot.Tests;

/// <summary>
/// Confirms the configuration files shipped with the repository still load and validate successfully.
/// Reference package: xUnit.
/// </summary>
/// <author>Codex</author>
/// <moderator>Tristan Brand</moderator>
public sealed class ShippedConfigurationTests
{
    private static readonly string RepoRoot = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    private static readonly string AppRoot = Path.Combine(
        RepoRoot, "src", "ST10467724_POE_ChatBot");

    private readonly ConfigLoader _loader = new(AppRoot);

    [Fact]
    public void ShippedPromptConfig_LoadsAndValidates()
    {
        PromptConfig config = _loader.LoadConfig<PromptConfig>(
            "Config/Data/PromptConfig.json",
            ConfigNames.PromptConfig);

        new PromptConfigValidator().Validate(config);
    }

    [Fact]
    public void ShippedChatbotConfig_LoadsAndValidates()
    {
        ChatbotConfig config = _loader.LoadConfig<ChatbotConfig>(
            "Config/Data/ChatbotConfig.json",
            ConfigNames.ChatbotConfig);

        new ChatbotConfigValidator().Validate(config);
    }

    [Fact]
    public void ShippedDisplayConfig_LoadsAndValidates()
    {
        DisplayConfig config = _loader.LoadConfig<DisplayConfig>(
            "Config/Data/DisplayConfig.json",
            ConfigNames.DisplayConfig);

        new DisplayConfigValidator().Validate(config);
    }
}
