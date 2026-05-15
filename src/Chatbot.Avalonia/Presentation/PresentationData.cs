namespace Chatbot.Avalonia.Presentation;

/// <summary>
/// Carries startup result data across chatbot layers.
/// </summary>
/// <author>Tristan Brand</author>
public sealed record StartupResult(
    bool ContinueChat,
    string UserName
);
