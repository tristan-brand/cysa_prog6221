using System.Windows.Input;
using Chatbot.Core.Config.Models;

namespace Chatbot.Wpf.ViewModels;

/// <summary>
/// Provides view state and commands for the startup view.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class StartupViewModel : ViewModelBase
{
    private readonly Action _beginChat;
    private string _userName = "Guest";

    public StartupViewModel(Action beginChat, ChatbotConfig config)
    {
        _beginChat = beginChat;
        BotName = WithFallback(config.Bot.Name, "CYSA");
        LogoText = BotName;
        AppName = FormatAppName(config.Bot);
        Tagline = WithFallback(config.Bot.Purpose, "Practical guidance for safer everyday decisions online.");
        StatusText = string.IsNullOrWhiteSpace(config.Bot.Version)
            ? "Ready to help"
            : $"Version {config.Bot.Version}";
        GreetingText = $"Welcome to {BotName}";
        NameInstruction = $"Enter your name to chat with {BotName}";
        BeginChatCommand = new RelayCommand(_beginChat);
    }

    public string BotName { get; }

    public string LogoText { get; }

    public string AppName { get; }

    public string Tagline { get; }

    public string StatusText { get; }

    public string GreetingText { get; }

    public string NameInstruction { get; }

    public string UserName
    {
        get => _userName;
        set => SetProperty(ref _userName, value);
    }

    public ICommand BeginChatCommand { get; }

    private static string FormatAppName(BotConfig bot)
    {
        string name = WithFallback(bot.Name, "CYSA");
        return string.IsNullOrWhiteSpace(bot.Version) ? name : $"{name} {bot.Version}";
    }

    private static string WithFallback(string? value, string fallback)
        => string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
}
