namespace ST10467724_POE_ChatBot.Services;

/// <summary>
/// Exposes the current time behind an interface so time-based responses can be tested predictably.
/// </summary>
/// <author>Tristan Brand</author>
public interface IClock
{
    DateTime Now { get; }
}
