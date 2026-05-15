using System.Text.Json;
using Chatbot.Core.Config.Loading;
using Chatbot.Core.Config.Models;
using Chatbot.Core.Config.Validation;

namespace Chatbot.Tests;

/// <summary>
/// Verifies config file behavior.
/// </summary>
/// <remarks>
/// Uses xUnit facts and theories. See <see href="https://xunit.net/docs/getting-started/v3/getting-started">xUnit.net getting started</see>
/// and <see href="https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-test">dotnet test documentation</see>.
/// </remarks>
/// <author>Codex</author>
public sealed class ConfigFileTests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    private static readonly string CoreRoot = Path.Combine(RepositoryRoot, "src", "Chatbot.Core");
    [Fact]
    public void Core_configs_load_and_validate()
    {
        var loader = new ConfigLoader(CoreRoot);

        var chatbot = loader.LoadConfig<ChatbotConfig>("Config/Data/ChatbotConfig.json", "Chatbot");

        new ChatbotConfigValidator().Validate(chatbot);

        Assert.NotEmpty(loader.LoadConfig<ResponseConfig>("Config/Data/ResponseConfig.json", "Response").Responses);
        Assert.NotEmpty(loader.LoadConfig<KeywordConfig>("Config/Data/KeywordConfig.json", "Keyword").Keywords);
        Assert.NotEmpty(loader.LoadConfig<SentimentConfig>("Config/Data/SentimentConfig.json", "Sentiment").Sentiments);
        Assert.NotEmpty(loader.LoadConfig<ToneConfig>("Config/Data/ToneConfig.json", "Tone").ToneOpeners);
        Assert.NotEmpty(loader.LoadConfig<ConversationFlowConfig>("Config/Data/ConversationFlowConfig.json", "Conversation flow").FollowUpPhrases);
    }

    [Theory]
    [InlineData("src/Chatbot.Tui")]
    [InlineData("src/Chatbot.Avalonia")]
    public void App_display_configs_load_and_validate(string projectPath)
    {
        var projectRoot = Path.Combine(RepositoryRoot, projectPath);
        var loader = new ConfigLoader(projectRoot);

        var display = loader.LoadConfig<DisplayConfig>("Config/Data/DisplayConfig.json", "Display");

        new DisplayConfigValidator().Validate(display);
    }

    [Theory]
    [InlineData("src/Chatbot.Tui")]
    [InlineData("src/Chatbot.Avalonia")]
    public void Appsettings_register_all_required_config_file_names(string projectPath)
    {
        var projectRoot = Path.Combine(RepositoryRoot, projectPath);
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(projectRoot, "appsettings.json")));

        var configFiles = document.RootElement
            .GetProperty("Paths")
            .GetProperty("ConfigFiles");

        Assert.Equal("Config/Data/DisplayConfig.json", configFiles.GetProperty("DisplayConfig").GetString());

        foreach (var requiredName in new[]
        {
            "ChatbotConfig",
            "ResponseConfig",
            "KeywordConfig",
            "SentimentConfig",
            "ToneConfig",
            "ConversationFlowConfig"
        })
        {
            Assert.Equal($"Config/Data/{requiredName}.json", configFiles.GetProperty(requiredName).GetString());
        }
    }

    [Theory]
    [InlineData("src/Chatbot.Tui")]
    [InlineData("src/Chatbot.Avalonia")]
    public void App_projects_only_own_display_config_source_file(string projectPath)
    {
        var configDirectory = Path.Combine(RepositoryRoot, projectPath, "Config", "Data");

        var fileNames = Directory
            .EnumerateFiles(configDirectory, "*.json")
            .Select(Path.GetFileName)
            .ToList();

        Assert.Equal(new[] { "DisplayConfig.json" }, fileNames);
    }

    [Fact]
    public void Keyword_response_links_match_shipped_response_ids()
    {
        var loader = new ConfigLoader(CoreRoot);
        var keywordConfig = loader.LoadConfig<KeywordConfig>("Config/Data/KeywordConfig.json", "Keyword");
        var responseConfig = loader.LoadConfig<ResponseConfig>("Config/Data/ResponseConfig.json", "Response");

        var responseIds = responseConfig.Responses
            .Select(response => response.Id)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var missingLinks = keywordConfig.Keywords
            .SelectMany(keyword => keyword.Links.Select(link => $"{keyword.Text}->{link.ResponseId}"))
            .Where(link => !responseIds.Contains(link.Split("->")[1]))
            .ToList();

        Assert.Empty(missingLinks);
    }

    [Fact]
    public void Shipped_conversation_flow_does_not_extract_username_from_contractions()
    {
        var loader = new ConfigLoader(CoreRoot);
        var config = loader.LoadConfig<ConversationFlowConfig>("Config/Data/ConversationFlowConfig.json", "Conversation flow");

        Assert.DoesNotContain(config.MemoryExtractionPatterns, pattern =>
            pattern.Key.Equals("UserName", StringComparison.OrdinalIgnoreCase) &&
            pattern.Pattern.Contains("i'm", StringComparison.OrdinalIgnoreCase));
    }
}
