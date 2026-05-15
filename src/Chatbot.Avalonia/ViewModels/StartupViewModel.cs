namespace Chatbot.Avalonia.ViewModels;

using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

/// <summary>
/// Provides view state and commands for the startup view.
/// </summary>
/// <remarks>
/// Uses CommunityToolkit.Mvvm command helpers.
/// See <see href="https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/">MVVM Toolkit documentation</see>.
/// </remarks>
/// <author>Tristan Brand</author>
public partial class StartupViewModel : ViewModelBase
{
    private readonly Action _beginChat;

    public StartupViewModel(Action beginChat)
    {
        _beginChat = beginChat;
        BeginChatCommand = new RelayCommand(_beginChat);
    }

    public string AppName { get; } = "Cyber Safety Chatbot";

    public string Tagline { get; } = "Practical guidance for safer everyday decisions online.";

    public string StatusText { get; } = "Ready to help";

    public ICommand BeginChatCommand { get; }
}
