namespace ST10467724_POE_ChatBot.Services;

/// <summary>
/// Supplies the current local system time for runtime features that depend on the clock.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
}
