using Microsoft.Extensions.Options;
using ST10467724_POE_ChatBot.Config.Loading;
using ST10467724_POE_ChatBot.Config.Validation;
using ST10467724_POE_ChatBot.Config.Models;
using ST10467724_POE_ChatBot.Services;
using ST10467724_POE_ChatBot.Core;
using ST10467724_POE_ChatBot.Input;
using ST10467724_POE_ChatBot.Output;
using ST10467724_POE_ChatBot.Ui.Views;
using ST10467724_POE_ChatBot.Ui.Presentation;
using ST10467724_POE_ChatBot.Ui;
using System.Media;

namespace ST10467724_POE_ChatBot.Startup;

/// <summary>
/// Loads configuration, validates it, composes the runtime object graph, and starts the selected application surface.
/// Reference package: Microsoft.Extensions.Options.
/// </summary>
/// <remarks>
/// In the project ownership model, AppRunner is the composition layer. It owns
/// runtime assembly by loading configuration, validating configuration, constructing
/// the object graph, and selecting the application surface to start.
/// </remarks>
/// <author>Tristan Brand</author>
/// <seealso cref="Ui.TerminalGuiChatApp"/>
/// <seealso cref="Core.Session"/>
public sealed class AppRunner
{
    private const string StartupGreetingAudioRelativePath = "Startup/cysa_greeting.wav";
    private readonly IConfigLoader _configLoader;
    private readonly PathsOptions _paths;
    private readonly IConfigValidator<PromptConfig> _promptValidator;
    private readonly IConfigValidator<ChatbotConfig> _chatbotValidator;
    private readonly IConfigValidator<DisplayConfig> _displayValidator;
    private readonly IClock _clock;
    private readonly IRandomProvider _random;

    public AppRunner(IConfigLoader configLoader,
        IOptions<PathsOptions> pathsOptions,
        IConfigValidator<PromptConfig> promptValidator,
        IConfigValidator<ChatbotConfig> chatbotValidator,
        IConfigValidator<DisplayConfig> displayValidator,
        IClock clock,
        IRandomProvider random)
    {
        _configLoader = configLoader;
        _paths = pathsOptions.Value;
        _promptValidator = promptValidator;
        _chatbotValidator = chatbotValidator;
        _displayValidator = displayValidator;
        _clock = clock;
        _random = random;
    }

    public async Task RunAsync()
    {
        string promptPath = GetRequiredPath(ConfigNames.PromptConfig);
        string chatbotPath = GetRequiredPath(ConfigNames.ChatbotConfig);
        string displayPath = GetRequiredPath(ConfigNames.DisplayConfig);

        var promptConfig = _configLoader.LoadConfig<PromptConfig>(promptPath, ConfigNames.PromptConfig);
        var chatbotConfig = _configLoader.LoadConfig<ChatbotConfig>(chatbotPath, ConfigNames.ChatbotConfig);
        var displayConfig = _configLoader.LoadConfig<DisplayConfig>(displayPath, ConfigNames.DisplayConfig);

        _promptValidator.Validate(promptConfig);
        _chatbotValidator.Validate(chatbotConfig);
        _displayValidator.Validate(displayConfig);

        var matcher = new PromptMatcher(promptConfig, chatbotConfig, _clock, _random);

        var chatWindow = new ChatWindow(chatbotConfig, displayConfig);
        var input = new TuiInputSource(chatWindow);

        var botContext = new ChatbotContext();
        var bot = new Chatbot(chatbotConfig, matcher, botContext);
        var guest = new User("Guest", input);

        var presenter = new ChatTranscriptPresenter(bot.Id, guest.Id);
        var output = new TuiOutputSink(
            chatWindow,
            presenter,
            chatbotConfig,
            PlayStartupGreetingAudio,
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

    private static void PlayStartupGreetingAudio()
    {
        if (!OperatingSystem.IsWindows())
            return;

        string audioPath = Path.Combine(AppContext.BaseDirectory, StartupGreetingAudioRelativePath);
        if (!File.Exists(audioPath))
            return;

        try
        {
            using var player = new SoundPlayer(audioPath);
            player.Load();
            player.PlaySync();
        }
        catch (Exception)
        {
            // Audio playback should never block the startup screen from loading.
        }
    }
}
