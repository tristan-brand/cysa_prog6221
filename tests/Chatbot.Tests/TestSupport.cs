using Chatbot.Core.Adapters;
using Chatbot.Core.Config.Models;
using Chatbot.Core.Contracts;
using Chatbot.Core.Conversation.Engine;
using Chatbot.Core.Services;

namespace Chatbot.Tests;

/// <summary>
/// Provides test support for chatbot behavior verification.
/// </summary>
/// <author>Codex</author>
internal sealed class FixedRandomProvider(int value = 0) : IRandomProvider
{
    public int Next(int maxValue)
    {
        if (maxValue <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxValue));

        return Math.Clamp(value, 0, maxValue - 1);
    }
}

/// <summary>
/// Provides test support for chatbot behavior verification.
/// </summary>
/// <author>Codex</author>
internal sealed class QueuedInputSource(params string?[] inputs) : IUserInputSource
{
    private readonly Queue<string?> _inputs = new(inputs);

    public Task<string?> ReadInputAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(_inputs.Count == 0 ? null : _inputs.Dequeue());
    }
}

/// <summary>
/// Provides test support for chatbot behavior verification.
/// </summary>
/// <author>Codex</author>
internal sealed class RecordingOutputSink : IOutputSink
{
    public bool InitializeCalled { get; private set; }
    public List<ConversationUpdate> Updates { get; } = [];
    public List<string> TextWrites { get; } = [];

    public Task InitializeAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        InitializeCalled = true;
        return Task.CompletedTask;
    }

    public Task PostConversationUpdateAsync(ConversationUpdate update, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        Updates.Add(update);
        return Task.CompletedTask;
    }

    public Task ClearAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        Updates.Clear();
        return Task.CompletedTask;
    }

    public Task WriteTextAsync(string text, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        TextWrites.Add(text);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Provides test support for chatbot behavior verification.
/// </summary>
/// <author>Codex</author>
internal sealed class ScriptedHost(string name, params TurnResult[] turns) : Host(name)
{
    private readonly Queue<TurnResult> _turns = new(turns);

    public List<ChatMessage> ReceivedMessages { get; } = [];

    public override Task<TurnResult> ProduceTurnAsync(Guid dest_id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(_turns.Count == 0
            ? new TurnResult(TurnAction.TerminateSession)
            : _turns.Dequeue());
    }

    public override void ReceiveMessage(ChatMessage msg)
    {
        ReceivedMessages.Add(msg);
    }
}

/// <summary>
/// Contains automated test code for the chatbot solution.
/// </summary>
/// <author>Codex</author>
internal static class TestConfigs
{
    public static ChatbotConfig ChatbotConfig() => new()
    {
        Bot = new BotConfig
        {
            Name = "TestBot",
            Version = "1.0",
            Purpose = "Test chatbot"
        },
        UiText = new UiTextConfig
        {
            InputPromptLabel = ">",
            InputSectionTitle = "Input",
            TypingLabel = "Typing",
            EmptyChatText = "No messages yet"
        },
        StartUpDisplay = new StartUpDisplayConfig
        {
            Enabled = false
        }
    };

    public static SentimentConfig SentimentConfig() => new()
    {
        DefaultSentiment = "Neutral",
        MinimumScore = 2,
        Sentiments =
        [
            new SentimentDefinition
            {
                Name = "Worried",
                Weight = 3,
                Phrases = ["worried", "stressed"]
            },
            new SentimentDefinition
            {
                Name = "Urgent",
                Weight = 4,
                Phrases = ["right now", "urgent"]
            }
        ]
    };

    public static ToneConfig ToneConfig() => new()
    {
        DefaultTone = "Neutral",
        ToneOpeners = new Dictionary<string, List<string>>
        {
            ["Neutral"] = ["Here is the short version: "],
            ["Worried"] = ["I know this can feel stressful. "]
        },
        Templates = new Dictionary<string, Dictionary<string, List<string>>>
        {
            ["ProblemAcknowledged"] = new()
            {
                ["Neutral"] = ["I can help with {title}. {actionPrompt}"],
                ["Worried"] = ["I know {title} can feel stressful. {actionPrompt}"]
            },
            ["ActionSteps"] = new()
            {
                ["Neutral"] = ["Start with these steps."],
                ["Worried"] = ["Take it step by step."]
            },
            ["FollowUpActionSteps"] = new()
            {
                ["Neutral"] = ["For {title}, continue with these steps."],
                ["Worried"] = ["For {title}, keep it manageable with these steps."]
            },
            ["ConsentAccepted"] = new()
            {
                ["Neutral"] = ["Here are the immediate steps."],
                ["Worried"] = ["Good call. Here are the immediate steps."]
            },
            ["ConsentDeclined"] = new()
            {
                ["Neutral"] = ["No problem. Ask when you are ready."],
                ["Worried"] = ["No problem. We can slow down."]
            }
        }
    };

    public static ResponseConfig ResponseConfig() => new()
    {
        SystemMessages = new SystemMessagesConfig
        {
            OpeningGreeting = "Hello [username]!",
            Introduction = "Intro",
            HelpHeader = "Help",
            HelpItems = ["Ask a cyber safety question."],
            Fallback = ["Fallback response."],
            Farewell = ["Goodbye."]
        },
        Responses =
        [
            new ResponseDefinition
            {
                Id = "incident_response",
                Intent = "IncidentResponse",
                Title = "account compromise",
                Header = "For a suspected account compromise:",
                Body =
                [
                    "Change the password from a clean device.",
                    "Enable multi-factor authentication."
                ],
                Priority = 1,
                RequiresActionOffer = true,
                ActionPrompt = "Would you like immediate steps for account compromise?",
                MemoryKey = "IncidentResponse:incident_response"
            },
            new ResponseDefinition
            {
                Id = "password_reset",
                Intent = "PasswordReset",
                Title = "password reset",
                Header = "For password resets:",
                Body =
                [
                    "Go to the official website yourself.",
                    "Avoid password reset links in suspicious messages."
                ],
                Priority = 2,
                RequiresActionOffer = false,
                ActionPrompt = "",
                MemoryKey = "PasswordReset:password_reset"
            }
        ]
    };

    public static ConversationFlowConfig ConversationFlowConfig() => new()
    {
        ProblemDisclosurePhrases = ["my email got hacked", "i got hacked"],
        HelpRequestPhrases = ["what should i do", "help me"],
        AffirmativePhrases = ["yes", "sure", "please"],
        NegativePhrases = ["no", "not now"],
        FollowUpPhrases = ["what should i do next", "what about that"],
        MemorySummaryPhrases = ["what do you know about me", "who am i", "what have you learnt"],
        MemoryExtractionPatterns =
        [
            new MemoryExtractionPattern
            {
                Key = "UserName",
                Pattern = @"\b(?:my name is|call me|you can call me)\s+([A-Za-z][A-Za-z'-]{1,30})\b"
            },
            new MemoryExtractionPattern
            {
                Key = "EmailProvider",
                Pattern = @"\b(?:i use|my email is with)\s+([A-Za-z][A-Za-z0-9.-]{1,30})\b"
            }
        ],
        PendingIssue = new PendingIssueConfig
        {
            Enabled = true,
            ExpiresAfterTurns = 3,
            MinimumResponseScore = 4
        },
        CompositeResponse = new CompositeResponseConfig
        {
            Enabled = true,
            MaximumResponses = 2,
            MinimumScore = 2,
            SecondaryResponseMinimumScore = 2,
            SecondaryWithinTopScore = 3
        }
    };
}
