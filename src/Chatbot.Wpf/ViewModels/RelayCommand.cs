using System.Windows.Input;

namespace Chatbot.Wpf.ViewModels;

/// <summary>
/// Supports the chatbot application runtime.
/// </summary>
/// <remarks>
/// Implements <see cref="ICommand"/> for WPF command binding.
/// See <see href="https://learn.microsoft.com/en-us/dotnet/desktop/wpf/">WPF documentation</see>
/// for commanding and binding concepts.
/// </remarks>
/// <author>Tristan Brand</author>
public sealed class RelayCommand(Action execute, Func<bool>? canExecute = null) : ICommand
{
    private readonly Action _execute = execute;
    private readonly Func<bool>? _canExecute = canExecute;

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
        => _canExecute?.Invoke() ?? true;

    public void Execute(object? parameter)
    {
        _execute();
    }

    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
