using ST10467724_POE_ChatBot.Config.Loading;
using ST10467724_POE_ChatBot.Config.Models;
using Xunit;

namespace ST10467724_POE_ChatBot.Tests;

/// <summary>
/// Verifies JSON configuration loading, path resolution, and error handling for <see cref="ConfigLoader"/>.
/// Reference package: xUnit.
/// </summary>
/// <author>Codex</author>
/// <moderator>Tristan Brand</moderator>
public sealed class ConfigLoaderTests : IDisposable
{
    private readonly string _tempDir;

    public ConfigLoaderTests()
    {
        // Each test class instance gets an isolated temporary directory for file-based config scenarios.
        _tempDir = Path.Combine(Path.GetTempPath(), "chatbot-config-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    [Fact]
    public void Constructor_Throws_OnBlankBasePath()
    {
        Assert.Throws<ArgumentException>(() => new ConfigLoader(" "));
    }

    [Fact]
    public void LoadConfig_Loads_FromRelativePath()
    {
        string configPath = Path.Combine(_tempDir, "chatbot.json");
        File.WriteAllText(configPath, """
        {
          "bot": {
            "name": "Helper",
            "version": "1.0",
            "purpose": "assist"
          },
          "messages": {
            "openingGreeting": "Hello",
            "introduction": "Intro",
            "helpHeader": "Help",
            "helpItems": ["one"],
            "fallback": ["fallback"],
            "farewell": ["bye"]
          },
          "uiText": {
            "inputPromptLabel": "You:",
            "inputSectionTitle": "Your turn",
            "typingLabel": "Typing",
            "emptyChatText": "Start chatting..."
          }
        }
        """);

        ConfigLoader loader = new(_tempDir);

        ChatbotConfig result = loader.LoadConfig<ChatbotConfig>("chatbot.json", "ChatbotConfig");

        Assert.Equal("Helper", result.Bot.Name);
        Assert.Equal("Hello", result.Messages.OpeningGreeting);
    }

    [Fact]
    public void LoadConfig_Loads_FromAbsolutePath()
    {
        string configPath = Path.Combine(_tempDir, "display.json");
        File.WriteAllText(configPath, """
        {
          "defaultWindowWidth": 70,
          "defaultWindowHeight": 20,
          "minWindowWidth": 40,
          "minWindowHeight": 10,
          "theme": {
            "primaryBorder": "#5FAFAF",
            "botMessage": "#0000AF",
            "userMessage": "#D7AF00",
            "timestamp": "#875FD7",
            "error": "#AF0000",
            "accent": "#00FFFF",
            "muted": "#585858"
          }
        }
        """);

        ConfigLoader loader = new(Path.Combine(_tempDir, "unused-base"));

        DisplayConfig result = loader.LoadConfig<DisplayConfig>(configPath, "DisplayConfig");

        Assert.Equal(70, result.DefaultWindowWidth);
        Assert.Equal("#5FAFAF", result.Theme.PrimaryBorder);
    }

    [Fact]
    public void LoadConfig_Throws_WhenPathMissing()
    {
        ConfigLoader loader = new(_tempDir);

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(
            () => loader.LoadConfig<PromptConfig>(" ", "PromptConfig"));

        Assert.Contains("Configuration path", ex.Message);
    }

    [Fact]
    public void LoadConfig_Throws_WhenFileNotFound()
    {
        ConfigLoader loader = new(_tempDir);

        FileNotFoundException ex = Assert.Throws<FileNotFoundException>(
            () => loader.LoadConfig<PromptConfig>("missing.json", "PromptConfig"));

        Assert.Contains("PromptConfig file not found.", ex.Message);
        Assert.EndsWith("missing.json", ex.FileName);
    }

    [Fact]
    public void LoadConfig_Throws_InvalidOperation_OnInvalidJson()
    {
        string configPath = Path.Combine(_tempDir, "invalid.json");
        File.WriteAllText(configPath, "{ invalid json ");

        ConfigLoader loader = new(_tempDir);

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(
            () => loader.LoadConfig<PromptConfig>("invalid.json", "PromptConfig"));

        Assert.Contains("invalid JSON", ex.Message);
        Assert.IsType<System.Text.Json.JsonException>(ex.InnerException);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }
}
