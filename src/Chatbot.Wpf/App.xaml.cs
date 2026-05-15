using System.Windows;
using Chatbot.Wpf.ViewModels;

namespace Chatbot.Wpf;

/// <summary>
/// Supports the chatbot application runtime.
/// </summary>
/// <remarks>
/// See <see href="https://learn.microsoft.com/en-us/dotnet/desktop/wpf/">WPF documentation</see>
/// for the desktop application model used by this host.
/// </remarks>
/// <author>Tristan Brand</author>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        MainWindow = new MainWindow
        {
            DataContext = new MainWindowViewModel()
        };
        MainWindow.Show();
    }
}
