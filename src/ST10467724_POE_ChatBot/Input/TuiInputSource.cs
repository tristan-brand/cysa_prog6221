using ST10467724_POE_ChatBot.Ui.Views;

namespace ST10467724_POE_ChatBot.Input;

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
