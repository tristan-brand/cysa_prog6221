namespace Chatbot.Core.Config.Models;

/// <summary>
/// Represents conversation flow rules for disclosures, help requests, consent, follow-ups, and memory extraction.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class ConversationFlowConfig
{
    public List<string> ProblemDisclosurePhrases { get; set; } = [];
    public List<string> HelpRequestPhrases { get; set; } = [];
    public List<string> AffirmativePhrases { get; set; } = [];
    public List<string> NegativePhrases { get; set; } = [];
    public List<string> FollowUpPhrases { get; set; } = [];
    public List<string> MemorySummaryPhrases { get; set; } = [];
    public List<MemoryExtractionPattern> MemoryExtractionPatterns { get; set; } = [];
    public PendingIssueConfig PendingIssue { get; set; } = new();
    public CompositeResponseConfig CompositeResponse { get; set; } = new();
}

/// <summary>
/// Describes a regular expression used to extract a named memory value from user input.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class MemoryExtractionPattern
{
    public string Key { get; set; } = string.Empty;
    public string Pattern { get; set; } = string.Empty;
}

/// <summary>
/// Configures how long a pending issue can be reused across conversation turns.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class PendingIssueConfig
{
    public bool Enabled { get; set; }
    public int ExpiresAfterTurns { get; set; }
    public int MinimumResponseScore { get; set; }
}

/// <summary>
/// Configures when multiple matching responses may be combined in one answer.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class CompositeResponseConfig
{
    public bool Enabled { get; set; }
    public int MaximumResponses { get; set; }
    public int MinimumScore { get; set; }
    public int SecondaryResponseMinimumScore { get; set; }
    public int SecondaryWithinTopScore { get; set; }
}
