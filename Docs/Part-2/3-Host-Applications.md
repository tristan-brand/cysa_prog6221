# Host Applications

Part 2 includes multiple host applications. They share `Chatbot.Core` but own their own presentation, input, output, startup, and display concerns.

## Chatbot.Tui

Project:

```text
src/Chatbot.Tui/Chatbot.Tui.csproj
```

Purpose:

- primary terminal UI host
- uses `Terminal.Gui`
- uses `Microsoft.Extensions.Hosting`

Important files:

- `Program.cs`
- `Startup/AppRunner.cs`
- `Ui/TerminalGuiChatApp.cs`
- `Ui/Views/ChatWindow.cs`
- `Input/TuiInputSource.cs`
- `Output/TuiOutputSink.cs`
- `Ui/Presentation/ChatTranscriptPresenter.cs`

Responsibilities:

- load host settings and display config
- load shared core config
- build parser/composer/session object graph
- show startup screen and chat UI
- collect terminal input through `ChatWindow`
- render transcript updates through `TuiOutputSink`

## Chatbot.Wpf

Project:

```text
src/Chatbot.Wpf/Chatbot.Wpf.csproj
```

Purpose:

- Windows desktop host
- uses WPF through `UseWPF`
- uses the shared core runtime

Important files:

- `App.xaml.cs`
- `MainWindow.xaml.cs`
- `Startup/AppRunner.cs`
- `ViewModels/`
- `Input/WpfInputSource.cs`
- `Output/WpfOutputSink.cs`
- `Presentation/ChatTranscriptPresenter.cs`

Responsibilities:

- load `appsettings.json`
- load shared core config plus WPF display config
- build `ChatViewModel`
- start a `Session`
- route UI-entered text through `WpfInputSource`
- render conversation updates through WPF view models

## Chatbot.Avalonia

Project:

```text
src/Chatbot.Avalonia/Chatbot.Avalonia.csproj
```

Purpose:

- cross-platform desktop host
- explicitly documented as a development/testing host
- uses Avalonia and CommunityToolkit.Mvvm

Package references:

- `Avalonia`
- `Avalonia.Desktop`
- `Avalonia.Themes.Fluent`
- `Avalonia.Fonts.Inter`
- `AvaloniaUI.DiagnosticsSupport`
- `CommunityToolkit.Mvvm`

Important files:

- `Program.cs`
- `App.axaml.cs`
- `Startup/AppRunner.cs`
- `ViewModels/`
- `Input/AvaloniaInputSource.cs`
- `Output/AvaloniaOutputSink.cs`
- `Presentation/ChatTranscriptPresenter.cs`

Responsibilities:

- exercise the shared runtime in an Avalonia UI
- provide a second desktop implementation path
- support development and testing of host/UI separation

## Chatbot.Console

Project:

```text
src/Chatbot.Console/Chatbot.Console.csproj
```

Purpose:

- minimal console runner
- explicitly documented as development/testing only
- useful for quick parser/composer checks without a UI framework

Important file:

```text
src/Chatbot.Console/Program.cs
```

Behavior:

- loads config from the output `Config/Data` folder
- constructs `PromptParser` and `ResponseComposer`
- reads lines from standard input
- prints composed bot responses
- exits on `/exit`

## Host-Specific Configuration

The TUI, WPF, and Avalonia hosts each have their own `appsettings.json` and display config. Shared chatbot config comes from `Chatbot.Core/Config/Data`.

This split allows shared behavior to stay consistent while each host controls its own display and startup details.

