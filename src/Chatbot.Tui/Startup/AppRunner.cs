using Microsoft.Extensions.Options;
using Chatbot.Core.Config.Loading;
using Chatbot.Core.Config.Validation;
using Chatbot.Core.Config.Models;
using Chatbot.Core.Services;
using Chatbot.Core.Conversation.Context;
using Chatbot.Core.Conversation.Engine;
using Chatbot.Core.Conversation.Parsing;
using Chatbot.Core.Conversation.Parsing.Tokenization;
using Chatbot.Core.Conversation.Composition;
using Chatbot.Tui.Input;
using Chatbot.Tui.Output;
using Chatbot.Tui.Ui.Views;
using Chatbot.Tui.Ui.Presentation;
using Chatbot.Tui.Ui;


namespace Chatbot.Tui.Startup;

/// <summary>
/// Loads configuration, validates it, composes the runtime object graph, and starts the selected application surface.
/// Reference package: Microsoft.Extensions.Options.
/// </summary>
/// <remarks>
/// In the project ownership model, AppRunner is the composition layer. It owns
/// runtime assembly by loading configuration, validating configuration, constructing
/// the object graph, and selecting the application surface to start.
/// See <see href="https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host">.NET Generic Host documentation</see>
/// for the hosting model used by this project.
/// </remarks>
/// <author>Tristan Brand</author>
/// <seealso cref="Ui.TerminalGuiChatApp"/>
/// <seealso cref="Core.Session"/>
public sealed class AppRunner
{
    private readonly IConfigLoader _configLoader;
    private readonly PathsOptions _paths;
    private readonly IConfigValidator<ChatbotConfig> _chatbotValidator;
    private readonly IConfigValidator<DisplayConfig> _displayValidator;
    private readonly IClock _clock;
    private readonly IRandomProvider _random;

    public AppRunner(IConfigLoader configLoader,
        IOptions<PathsOptions> pathsOptions,
        IConfigValidator<ChatbotConfig> chatbotValidator,
        IConfigValidator<DisplayConfig> displayValidator,
        IClock clock,
        IRandomProvider random)
    {
        _configLoader = configLoader;
        _paths = pathsOptions.Value;
        _chatbotValidator = chatbotValidator;
        _displayValidator = displayValidator;
        _clock = clock;
        _random = random;
    }

    public async Task RunAsync()
    {
        string chatbotPath = GetRequiredPath(ConfigNames.ChatbotConfig);
        string displayPath = GetRequiredPath(ConfigNames.DisplayConfig);
        string responsePath = GetRequiredPath(ConfigNames.ResponseConfig);
        string keywordPath = GetRequiredPath(ConfigNames.KeywordConfig);
        string sentimentPath = GetRequiredPath(ConfigNames.SentimentConfig);
        string tonePath = GetRequiredPath(ConfigNames.ToneConfig);
        string flowPath = GetRequiredPath(ConfigNames.ConversationFlowConfig);

        var chatbotConfig = _configLoader.LoadConfig<ChatbotConfig>(chatbotPath, ConfigNames.ChatbotConfig);
        var displayConfig = _configLoader.LoadConfig<DisplayConfig>(displayPath, ConfigNames.DisplayConfig);
        var responseConfig = _configLoader.LoadConfig<ResponseConfig>(responsePath, ConfigNames.ResponseConfig);
        var keywordConfig = _configLoader.LoadConfig<KeywordConfig>(keywordPath, ConfigNames.KeywordConfig);
        var sentimentConfig = _configLoader.LoadConfig<SentimentConfig>(sentimentPath, ConfigNames.SentimentConfig);
        var toneConfig = _configLoader.LoadConfig<ToneConfig>(tonePath, ConfigNames.ToneConfig);
        var conversationFlowConfig = _configLoader.LoadConfig<ConversationFlowConfig>(flowPath, ConfigNames.ConversationFlowConfig);

        _chatbotValidator.Validate(chatbotConfig);
        _displayValidator.Validate(displayConfig);
        // TODO: other validators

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

        var chatWindow = new ChatWindow(chatbotConfig, displayConfig);
        var input = new TuiInputSource(chatWindow);

        var botContext = new ChatbotContext();
        var bot = new Bot(chatbotConfig, responseConfig, parser, composer, botContext);
        var guest = new User("Guest", input);

        var presenter = new ChatTranscriptPresenter(bot.Id, guest.Id);
        var output = new TuiOutputSink(
            chatWindow,
            presenter,
            chatbotConfig,
            name =>
            {
                guest.Rename(name);
                botContext.UpdateUserName(name);
            });

        var session = new Session(output, bot, guest);

        var app = new TerminalGuiChatApp(chatWindow, session);
        await app.RunAsync();

        return;
    }

    private string GetRequiredPath(string configName)
    {
        if (!_paths.ConfigFiles.TryGetValue(configName, out string? path) || string.IsNullOrWhiteSpace(path))
        {
            throw new InvalidOperationException($"Path for {configName} is missing in configuration.");
        }
        return path;
    }
}
