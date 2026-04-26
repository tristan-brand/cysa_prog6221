namespace ST10467724_POE_ChatBot.Input;

/// <summary>
/// Defines a source that can asynchronously provide the next line of user input to the conversation loop.
/// </summary>
/// <author>Tristan Brand</author>
public interface IUserInputSource
{
    Task<string?> ReadInputAsync(CancellationToken ct = default);
}
