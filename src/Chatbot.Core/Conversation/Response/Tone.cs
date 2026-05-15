namespace Chatbot.Core.Conversation.Response;

/// <summary>
/// In-progress response refactor tone vocabulary aligned to ToneConfig keys.
/// </summary>
/// <author>Tristan Brand</author>
public enum Tone
{
    Neutral,
    Worried,
    Confused,
    Frustrated,
    Urgent,
    Calm,
}

/// <summary>
/// Converts between in-progress response tone values and ToneConfig string keys.
/// </summary>
/// <author>Tristan Brand</author>
public static class Tones
{
    public static Tone FromString(string? value)
    {
        return Enum.TryParse<Tone>(value, ignoreCase: true, out var tone)
            ? tone
            : Tone.Neutral;
    }

    public static string ToConfigKey(Tone tone)
    {
        return tone.ToString();
    }
}
