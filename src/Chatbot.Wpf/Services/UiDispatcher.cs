using System.Windows;

namespace Chatbot.Wpf.Services;

/// <summary>
/// Supports the chatbot application runtime.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class UiDispatcher
{
    public void Post(Action action)
    {
        Application.Current.Dispatcher.BeginInvoke(action);
    }
}
