using Chatbot.Core.Config.Models;
using Chatbot.Wpf.Startup;

namespace Chatbot.Wpf.ViewModels;

/// <summary>
/// Provides view state and commands for the main window view.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly AppRunner _appRunner = new();
    private ViewModelBase _currentViewModel;
    private readonly StartupViewModel _startupViewModel;

    public MainWindowViewModel()
    {
        ChatbotConfig chatbotConfig = _appRunner.LoadChatbotConfig();
        WindowTitle = FormatWindowTitle(chatbotConfig.Bot);
        _startupViewModel = new StartupViewModel(OpenChat, chatbotConfig);
        _currentViewModel = _startupViewModel;
    }

    public string WindowTitle { get; }

    public ViewModelBase CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    private void OpenChat()
    {
        CurrentViewModel = _appRunner.CreateChatViewModel(_startupViewModel.UserName);
    }

    private static string FormatWindowTitle(BotConfig bot)
    {
        string name = string.IsNullOrWhiteSpace(bot.Name) ? "Cyber Safety Chatbot" : bot.Name.Trim();
        return string.IsNullOrWhiteSpace(bot.Version) ? name : $"{name} {bot.Version.Trim()}";
    }
}
