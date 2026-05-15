using Avalonia;
using System;

namespace Chatbot.Avalonia;

/// <summary>
/// Development and testing Avalonia entry point for the cross-platform desktop prototype.
/// </summary>
/// <remarks>
/// This application host is not the production release target; it exists to exercise
/// the shared chatbot runtime in an Avalonia desktop environment.
/// Reference packages: Avalonia, Avalonia.Desktop, Avalonia.Themes.Fluent,
/// Avalonia.Fonts.Inter, and AvaloniaUI.DiagnosticsSupport.
/// See <see href="https://docs.avaloniaui.net/docs/get-started/">Avalonia getting started</see>
/// for the desktop application setup pattern used here.
/// </remarks>
/// <author>Tristan Brand</author>
sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
