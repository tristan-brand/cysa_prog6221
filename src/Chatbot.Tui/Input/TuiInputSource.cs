using Chatbot.Tui.Ui.Views;
using Chatbot.Core.Adapters;

namespace Chatbot.Tui.Input;

/// <summary>
/// Reads user input from the terminal chat window.
/// Reference package: Terminal.Gui, via <see cref="ChatWindow"/>.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class TuiInputSource(ChatWindow window) : IUserInputSource
{
    private readonly ChatWindow _window = window;

    public Task<string?> ReadInputAsync(CancellationToken ct = default)
        => _window.WaitForInputAsync();
}
