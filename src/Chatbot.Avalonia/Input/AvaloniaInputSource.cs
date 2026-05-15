using Chatbot.Core.Adapters;
using System.Threading.Channels;

namespace Chatbot.Avalonia.Input;

/// <summary>
/// Adapts UI input into chatbot conversation turns.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class AvaloniaInputSource : IUserInputSource
{
    private readonly Channel<string?> _input = Channel.CreateUnbounded<string?>();

    public async Task<string?> ReadInputAsync(CancellationToken ct = default)
    {
        return await _input.Reader.ReadAsync(ct);
    }

    public void Submit(string input)
    {
        _input.Writer.TryWrite(input);
    }

    public void Complete()
    {
        _input.Writer.TryComplete();
    }
}
