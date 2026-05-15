namespace Chatbot.Avalonia.Startup;

using System.Text.Json;
using Chatbot.Avalonia.Input;
using Chatbot.Avalonia.Output;
using Chatbot.Avalonia.Presentation;
using Chatbot.Avalonia.Services;
using Chatbot.Avalonia.ViewModels;
using Chatbot.Core.Config.Loading;
using Chatbot.Core.Config.Models;
using Chatbot.Core.Config.Validation;
using Chatbot.Core.Conversation.Composition;
using Chatbot.Core.Conversation.Context;
using Chatbot.Core.Conversation.Engine;
using Chatbot.Core.Conversation.Parsing;
using Chatbot.Core.Conversation.Parsing.Tokenization;
using Chatbot.Core.Services;

/// <summary>
/// Bootstraps configuration, services, and host UI integration for the application.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class AppRunner
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IConfigLoader _configLoader = new ConfigLoader(AppContext.BaseDirectory);
    private readonly IConfigValidator<ChatbotConfig> _chatbotValidator = new ChatbotConfigValidator();
    private readonly IConfigValidator<DisplayConfig> _displayValidator = new DisplayConfigValidator();
    private readonly IRandomProvider _random = new SystemRandomProvider();

    public ChatViewModel CreateChatViewModel()
    {
        PathsOptions paths = LoadPaths();

        var chatbotConfig = Load<ChatbotConfig>(paths, ConfigNames.ChatbotConfig);
        var displayConfig = Load<DisplayConfig>(paths, ConfigNames.DisplayConfig);
        var responseConfig = Load<ResponseConfig>(paths, ConfigNames.ResponseConfig);
        var keywordConfig = Load<KeywordConfig>(paths, ConfigNames.KeywordConfig);
        var sentimentConfig = Load<SentimentConfig>(paths, ConfigNames.SentimentConfig);
        var toneConfig = Load<ToneConfig>(paths, ConfigNames.ToneConfig);
        var conversationFlowConfig = Load<ConversationFlowConfig>(paths, ConfigNames.ConversationFlowConfig);

        _chatbotValidator.Validate(chatbotConfig);
        _displayValidator.Validate(displayConfig);

        var parser = new PromptParser(
            new PromptTokenizer(keywordConfig),
            sentimentConfig,
            conversationFlowConfig);

        var composer = new ResponseComposer(
            responseConfig,
            sentimentConfig,
            toneConfig,
            conversationFlowConfig,
            _random);

        var input = new AvaloniaInputSource();
        var viewModel = new ChatViewModel(input);

        var botContext = new ChatbotContext();
        var bot = new Bot(chatbotConfig, responseConfig, parser, composer, botContext);
        var guest = new User("Guest", input);

        var presenter = new ChatTranscriptPresenter(bot.Id, guest.Id);
        var output = new AvaloniaOutputSink(
            viewModel,
            presenter,
            new UiDispatcher());

        var session = new Session(output, bot, guest);
        viewModel.StartSession(session);

        return viewModel;
    }

    private T Load<T>(PathsOptions paths, string configName) where T : class
    {
        string path = GetRequiredPath(paths, configName);
        return _configLoader.LoadConfig<T>(path, configName);
    }

    private static string GetRequiredPath(PathsOptions paths, string configName)
    {
        if (!paths.ConfigFiles.TryGetValue(configName, out string? path) || string.IsNullOrWhiteSpace(path))
        {
            throw new InvalidOperationException($"Path for {configName} is missing in configuration.");
        }

        return path;
    }

    private static PathsOptions LoadPaths()
    {
        string settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        if (!File.Exists(settingsPath))
        {
            throw new FileNotFoundException("Avalonia appsettings file not found.", settingsPath);
        }

        string json = File.ReadAllText(settingsPath);
        AppSettings settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions)
            ?? throw new InvalidOperationException("Avalonia appsettings could not be parsed.");

        return settings.Paths;
    }

    private sealed class AppSettings
    {
        public PathsOptions Paths { get; set; } = new();
    }
}
