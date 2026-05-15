using System.Collections.ObjectModel;
using Chatbot.Core.Config.Models;
using Chatbot.Core.Conversation.Context;
using Chatbot.Core.Conversation.Engine;
using Chatbot.Wpf.Input;

namespace Chatbot.Wpf.ViewModels;

/// <summary>
/// Provides view state and commands for the chat view.
/// </summary>
/// <remarks>
/// Implements WPF/MVVM-style state and command binding.
/// See <see href="https://learn.microsoft.com/en-us/dotnet/desktop/wpf/">WPF documentation</see>
/// for binding and desktop UI concepts.
/// </remarks>
/// <author>Tristan Brand</author>
public sealed class ChatViewModel : ViewModelBase
{
    private readonly WpfInputSource _input;
    private readonly ChatbotContext _context;
    private readonly CancellationTokenSource _sessionCancellation = new();
    private string _draftMessage = string.Empty;
    private string _conversationStatus = "Starting";
    private string _userName;

    public ChatViewModel(WpfInputSource input, ChatbotConfig config, ChatbotContext context)
    {
        _input = input;
        _context = context;
        _userName = context.UserName;
        BotName = WithFallback(config.Bot.Name, "CYSA");
        BotInitials = BuildInitials(BotName);
        BotVersion = config.Bot.Version?.Trim() ?? string.Empty;
        ConversationTitle = WithFallback(config.UiText.InputSectionTitle, $"Chat with {BotName}");
        ConversationSubtitle = WithFallback(config.Bot.Purpose, "Ask a question and get practical next steps.");
        InputPromptLabel = WithFallback(config.UiText.InputPromptLabel, "You:");
        SendMessageCommand = new RelayCommand(SendMessage, CanSendMessage);
    }

    public ObservableCollection<ChatMessageViewModel> Messages { get; } = [];

    public RelayCommand SendMessageCommand { get; }

    public string BotName { get; }

    public string BotInitials { get; }

    public string BotVersion { get; }

    public string ConversationTitle { get; }

    public string ConversationSubtitle { get; }

    public string InputPromptLabel { get; }

    public string UserName
    {
        get => _userName;
        private set => SetProperty(ref _userName, value);
    }

    public string UserStatusText => $"Chatting as {UserName}";

    public string DraftMessage
    {
        get => _draftMessage;
        set
        {
            if (SetProperty(ref _draftMessage, value))
            {
                SendMessageCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string ConversationStatus
    {
        get => _conversationStatus;
        private set => SetProperty(ref _conversationStatus, value);
    }

    public void ReplaceMessages(IReadOnlyList<ChatMessageViewModel> messages)
    {
        Messages.Clear();

        foreach (ChatMessageViewModel message in messages)
        {
            Messages.Add(message);
        }
    }

    public void RefreshUserName()
    {
        if (UserName != _context.UserName)
        {
            UserName = _context.UserName;
            OnPropertyChanged(nameof(UserStatusText));
        }
    }

    public void StartSession(Session session)
    {
        _ = RunSessionAsync(session);
    }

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

    private static string WithFallback(string? value, string fallback)
        => string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

    private static string BuildInitials(string value)
    {
        string[] parts = value
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length == 0)
            return "CY";

        string initials = string.Concat(parts.Take(2).Select(part => char.ToUpperInvariant(part[0])));
        return initials.Length > 4 ? initials[..4] : initials;
    }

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
