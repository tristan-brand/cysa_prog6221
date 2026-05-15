namespace Chatbot.Avalonia.ViewModels;

using Chatbot.Avalonia.Startup;
using CommunityToolkit.Mvvm.ComponentModel;

/// <summary>
/// Provides view state and commands for the main window view.
/// </summary>
/// <author>Tristan Brand</author>
public partial class MainWindowViewModel : ViewModelBase
{
    private readonly AppRunner _appRunner = new();

    [ObservableProperty]
    private ViewModelBase _currentViewModel;

    public MainWindowViewModel()
    {
        _currentViewModel = new StartupViewModel(OpenChat);
    }

    private void OpenChat()
    {
        CurrentViewModel = _appRunner.CreateChatViewModel();
    }
}
