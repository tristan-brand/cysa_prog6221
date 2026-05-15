using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Chatbot.Wpf.ViewModels;

namespace Chatbot.Wpf.Views;

/// <summary>
/// Code-behind for the chat view.
/// </summary>
/// <author>Tristan Brand</author>
public partial class ChatView : UserControl
{
    public ChatView()
    {
        InitializeComponent();
        DataContextChanged += HandleDataContextChanged;
    }

    private void HandleDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is ChatViewModel oldViewModel)
        {
            oldViewModel.Messages.CollectionChanged -= HandleMessagesChanged;
        }

        if (e.NewValue is ChatViewModel newViewModel)
        {
            newViewModel.Messages.CollectionChanged += HandleMessagesChanged;
        }
    }

    private void HandleMessagesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        TranscriptScrollViewer.ScrollToEnd();
    }

    private void HandleMessageInputPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
        {
            return;
        }

        if (DataContext is not ChatViewModel viewModel ||
            !viewModel.SendMessageCommand.CanExecute(null))
        {
            return;
        }

        viewModel.SendMessageCommand.Execute(null);
        e.Handled = true;
    }
}
