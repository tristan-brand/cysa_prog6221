namespace Chatbot.Avalonia.ViewModels;

using System.Collections.ObjectModel;
using Chatbot.Avalonia.Input;
using Chatbot.Core.Conversation.Engine;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

/// <summary>
/// Provides view state and commands for the chat view.
/// </summary>
/// <remarks>
/// Uses CommunityToolkit.Mvvm source generators for observable properties and relay commands.
/// See <see href="https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/">MVVM Toolkit documentation</see>.
/// </remarks>
/// <author>Tristan Brand</author>
public partial class ChatViewModel : ViewModelBase
{
    private readonly AvaloniaInputSource _input;
    private readonly CancellationTokenSource _sessionCancellation = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendMessageCommand))]
    private string _draftMessage = string.Empty;

    [ObservableProperty]
    private string _conversationStatus = "Starting";

    public ChatViewModel(AvaloniaInputSource input)
    {
        _input = input;
    }

    public ObservableCollection<ChatMessageViewModel> Messages { get; } = [];

    public string ConversationTitle { get; } = "Cyber safety assistant";

    public string MessagePlaceholder { get; } = "Type your question or describe the situation...";

    public void ReplaceMessages(IReadOnlyList<ChatMessageViewModel> messages)
    {
        Messages.Clear();

        foreach (ChatMessageViewModel message in messages)
        {
            Messages.Add(message);
        }
    }

    public void StartSession(Session session)
    {
        _ = RunSessionAsync(session);
    }

    [RelayCommand(CanExecute = nameof(CanSendMessage))]
    private void SendMessage()
    {
        string message = DraftMessage.Trim();
        if (message.Length == 0)
            return;

        DraftMessage = string.Empty;
        _input.Submit(message);
    }

    private bool CanSendMessage()
        => !string.IsNullOrWhiteSpace(DraftMessage);

    private async Task RunSessionAsync(Session session)
    {
        try
        {
            ConversationStatus = "Online";
            await session.RunAsync(_sessionCancellation.Token);
            ConversationStatus = "Ended";
        }
        catch (OperationCanceledException)
        {
            ConversationStatus = "Cancelled";
        }
        catch (Exception ex)
        {
            ConversationStatus = "Error";
            Messages.Add(new ChatMessageViewModel(
                "System",
                $"The chat engine could not continue: {ex.Message}",
                true));
        }
        finally
        {
            _input.Complete();
        }
    }
}
