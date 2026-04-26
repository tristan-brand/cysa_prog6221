using ST10467724_POE_ChatBot.Contracts;

namespace ST10467724_POE_ChatBot.Output;

/// <summary>
/// Defines an output channel that can initialize presentation state, react to transcript updates, and emit text.
/// </summary>
/// <author>Tristan Brand</author>
public interface IOutputSink
{
    Task InitializeAsync(CancellationToken ct = default);
    Task PostConversationUpdateAsync(ConversationUpdate update, CancellationToken ct = default);
    Task WriteTextAsync(string text, CancellationToken ct = default);
}
