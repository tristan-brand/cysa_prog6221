using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using Avalonia.Markup.Xaml;
using Chatbot.Avalonia.ViewModels;
using Chatbot.Avalonia.Views;

namespace Chatbot.Avalonia;

/// <summary>
/// Development and testing Avalonia application shell for resolving views and styles.
/// </summary>
/// <remarks>
/// Reference packages: Avalonia, Avalonia.Desktop, Avalonia.Themes.Fluent,
/// Avalonia.Fonts.Inter, and AvaloniaUI.DiagnosticsSupport.
/// See <see href="https://docs.avaloniaui.net/">Avalonia documentation</see>
/// for application lifetime, XAML, themes, and desktop hosting.
/// </remarks>
/// <author>Tristan Brand</author>
public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
