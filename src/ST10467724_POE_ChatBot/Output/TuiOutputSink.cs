using ST10467724_POE_ChatBot.Ui.Views;
using ST10467724_POE_ChatBot.Contracts;
using ST10467724_POE_ChatBot.Ui.Presentation;
using ST10467724_POE_ChatBot.Config.Models;
using Terminal.Gui;

namespace ST10467724_POE_ChatBot.Output;

/// <summary>
/// Pushes conversation updates into the terminal UI, including the startup screen, transcript refreshes, and typing feedback.
/// Reference package: Terminal.Gui.
/// </summary>
/// <remarks>
/// This sink adapts session events to <c>Terminal.Gui</c> main-loop updates so the UI stays responsive
/// while conversation work continues asynchronously.
/// </remarks>
/// <author>Tristan Brand</author>
public sealed class TuiOutputSink(
    ChatWindow window,
    ChatTranscriptPresenter presenter,
    ChatbotConfig config,
    Action playStartupAudio,
    Action<string> applyUserName
) : IOutputSink
{
    private readonly ChatWindow _window = window
        ?? throw new ArgumentNullException(nameof(window));
    private readonly ChatTranscriptPresenter _presenter = presenter
        ?? throw new ArgumentNullException(nameof(presenter));
    private readonly ChatbotConfig _config = config
        ?? throw new ArgumentNullException(nameof(config));
    private readonly Action _playStartupAudio = playStartupAudio
        ?? throw new ArgumentNullException(nameof(playStartupAudio));
    private readonly Action<string> _applyUserName = applyUserName
        ?? throw new ArgumentNullException(nameof(applyUserName));

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        if (!_config.StartUpDisplay.Enabled)
            return;

        TaskCompletionSource<Task<StartupScreenResult>> startupWaitSource = new(
            TaskCreationOptions.RunContinuationsAsynchronously);

        Application.MainLoop?.Invoke(() =>
        {
            _window.ShowStartupScreen(
                _config.StartUpDisplay.AsciiArt,
                _config.StartUpDisplay.TipsHeader,
                _config.StartUpDisplay.Tips);

            startupWaitSource.SetResult(_window.WaitForStartupAcknowledgementAsync());
        });

        Task<StartupScreenResult> startupWait = await startupWaitSource.Task;
        _playStartupAudio();
        StartupScreenResult result = await startupWait.WaitAsync(ct);

        if (!result.ContinueChat)
            throw new OperationCanceledException("Startup screen exited by user.", ct);

        _applyUserName(string.IsNullOrWhiteSpace(result.UserName) ? "Guest" : result.UserName);
    }

    public async Task PostConversationUpdateAsync(
        ConversationUpdate update,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(update);

        IReadOnlyList<ChatMessageViewModel> presentedHistory =
            _presenter.PresentMany(update.History);

        ChatMessageViewModel latestMessage =
            _presenter.Present(update.LatestMessage);

        bool isBot = latestMessage.Kind == ChatMessageKind.Bot;

        if (!isBot)
        {
            Application.MainLoop?.Invoke(() => _window.RenderMessages(presentedHistory));
            return;
        }

        Application.MainLoop?.Invoke(() =>
        {
            _window.ShowTypingIndicator(_config.UiText.TypingLabel);
            _window.RenderMessages(presentedHistory.Take(presentedHistory.Count - 1).ToList());
        });

        await Task.Delay(900, ct);

        Application.MainLoop?.Invoke(() =>
        {
            _window.HideTypingIndicator();
            _window.RenderMessages(presentedHistory);
        });
    }

    public Task WriteTextAsync(string text, CancellationToken ct = default)
        => Task.CompletedTask;
}
