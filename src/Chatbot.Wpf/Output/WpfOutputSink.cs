using Chatbot.Core.Adapters;
using Chatbot.Core.Contracts;
using Chatbot.Wpf.Presentation;
using Chatbot.Wpf.Services;
using Chatbot.Wpf.ViewModels;

namespace Chatbot.Wpf.Output;

/// <summary>
/// Adapts chatbot conversation updates for presentation in the host UI.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class WpfOutputSink(
    ChatViewModel viewModel,
    ChatTranscriptPresenter presenter,
    UiDispatcher dispatcher
) : IOutputSink
{
    private readonly ChatViewModel _viewModel = viewModel;
    private readonly ChatTranscriptPresenter _presenter = presenter;
    private readonly UiDispatcher _dispatcher = dispatcher;

    public Task InitializeAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }

    public Task PostConversationUpdateAsync(ConversationUpdate update, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(update);

        IReadOnlyList<ChatMessageViewModel> messages = _presenter.PresentMany(update.History);

        _dispatcher.Post(() =>
        {
            _viewModel.ReplaceMessages(messages);
            _viewModel.RefreshUserName();
        });

        return Task.CompletedTask;
    }

    public Task WriteTextAsync(string text, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }
}
