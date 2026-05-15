namespace Chatbot.Core.Conversation.Response;

/// <summary>
/// In-progress response refactor model excluded from the current release build.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class Response
{
    public string? Opener { get; set; }
    public List<string>? Content { get; set; }
    public string? Closer { get; set; }
    public Tone Tone { get; set; } = Tone.Neutral;

    public string Text
    {
        get
        {
            var lines = new List<string>();

            AddLine(Opener);

            if (Content is not null)
            {
                foreach (var item in Content)
                    AddLine(item);
            }

            AddLine(Closer);

            return lines.Count == 0
                ? string.Empty
                : string.Join(Environment.NewLine, lines) + Environment.NewLine;

            void AddLine(string? value)
            {
                if (!string.IsNullOrWhiteSpace(value))
                    lines.Add(value.Trim());
            }
        }
    }
}
