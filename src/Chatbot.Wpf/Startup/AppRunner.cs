using System.IO;
using System.Text.Json;
using Chatbot.Core.Config.Loading;
using Chatbot.Core.Config.Models;
using Chatbot.Core.Config.Validation;
using Chatbot.Core.Conversation.Composition;
using Chatbot.Core.Conversation.Context;
using Chatbot.Core.Conversation.Engine;
using Chatbot.Core.Conversation.Parsing;
using Chatbot.Core.Conversation.Parsing.Tokenization;
using Chatbot.Core.Services;
using Chatbot.Wpf.Input;
using Chatbot.Wpf.Output;
using Chatbot.Wpf.Presentation;
using Chatbot.Wpf.Services;
using Chatbot.Wpf.ViewModels;

namespace Chatbot.Wpf.Startup;

/// <summary>
/// Bootstraps configuration, services, and host UI integration for the application.
/// </summary>
/// <remarks>
/// See <see href="https://learn.microsoft.com/en-us/dotnet/desktop/wpf/">WPF documentation</see>
/// for the desktop host model used by this project.
/// </remarks>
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

    public ChatbotConfig LoadChatbotConfig()
    {
        PathsOptions paths = LoadPaths();
        var chatbotConfig = Load<ChatbotConfig>(paths, ConfigNames.ChatbotConfig);
        _chatbotValidator.Validate(chatbotConfig);
        return chatbotConfig;
    }

    public ChatViewModel CreateChatViewModel(string? userName)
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

        var input = new WpfInputSource();

        string displayName = string.IsNullOrWhiteSpace(userName) ? "Guest" : userName.Trim();
        var botContext = new ChatbotContext();
        botContext.UpdateUserName(displayName);
        var viewModel = new ChatViewModel(input, chatbotConfig, botContext);
        var bot = new Bot(chatbotConfig, responseConfig, parser, composer, botContext);
        var guest = new User(displayName, input);

        var presenter = new ChatTranscriptPresenter(bot.Id, guest.Id);
        var output = new WpfOutputSink(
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
            throw new FileNotFoundException("WPF appsettings file not found.", settingsPath);
        }

        string json = File.ReadAllText(settingsPath);
        AppSettings settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions)
            ?? throw new InvalidOperationException("WPF appsettings could not be parsed.");

        return settings.Paths;
    }

    private sealed class AppSettings
    {
        public PathsOptions Paths { get; set; } = new();
    }
}
