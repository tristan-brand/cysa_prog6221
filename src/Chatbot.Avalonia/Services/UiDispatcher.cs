using Avalonia.Threading;

namespace Chatbot.Avalonia.Services;

/// <summary>
/// Supports the chatbot application runtime.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class UiDispatcher
{
    public void Post(Action action)
    {
        Dispatcher.UIThread.Post(action);
    }
}
