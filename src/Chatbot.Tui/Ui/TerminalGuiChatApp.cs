using Terminal.Gui;
using Chatbot.Core.Conversation.Engine;
using Chatbot.Tui.Ui.Presentation;
using Chatbot.Tui.Ui.Views;

namespace Chatbot.Tui.Ui;

/// <summary>
/// Hosts the terminal chat application by initializing <c>Terminal.Gui</c>,
/// attaching the main chat window, and keeping the terminal UI alive while the session runs.
/// Reference package: Terminal.Gui.
/// </summary>
/// <remarks>
/// In the project ownership model, TerminalGuiChatApp is the terminal host layer.
/// It owns terminal UI lifetime and event-loop orchestration for the Terminal.Gui
/// experience while delegating conversation progression to Session.
/// See <see href="https://gui-cs.github.io/Terminal.Gui/">Terminal.Gui documentation</see>
/// for application lifecycle and main-loop concepts.
/// </remarks>
/// <author>Tristan Brand</author>
/// <seealso cref="Core.Session"/>
/// <seealso cref="Views.ChatWindow"/>
public sealed class TerminalGuiChatApp
{
    private readonly ChatWindow _window;
    private readonly Session _session;

    public TerminalGuiChatApp(ChatWindow window, Session session)
    {
        _window = window ?? throw new ArgumentNullException(nameof(window));
        _session = session ?? throw new ArgumentNullException(nameof(session));
    }

    public Task RunAsync()
    {
        Exception? sessionError = null;

        // Terminal.Gui requires explicit lifecycle management around its event loop.
        Application.Init();

        try
        {
            _window.ApplyTheme();
            _window.RenderMessages(Array.Empty<ChatMessageViewModel>());

            var top = Application.Top;
            top.Add(_window);

            _ = Task.Run(async () =>
            {
                try
                {
                    await _session.RunAsync();
                }
                catch (Exception ex)
                {
                    sessionError = ex;
                }
                finally
                {
                    Application.MainLoop?.Invoke(() => Application.RequestStop());
                }
            });

            Application.Run();
        }
        finally
        {
            Application.Shutdown();
        }

        if (sessionError is not null)
            return Task.FromException(sessionError);

        return Task.CompletedTask;
    }
}
