using ST10467724_POE_ChatBot.Config.Models;
using ST10467724_POE_ChatBot.Contracts;
using ST10467724_POE_ChatBot.Core;
using ST10467724_POE_ChatBot.Input;
using ST10467724_POE_ChatBot.Output;
using ST10467724_POE_ChatBot.Services;
using Xunit;

namespace ST10467724_POE_ChatBot.Tests;

/// <summary>
/// Exercises the core conversation flow, including users, the chatbot, prompt matching, and session orchestration.
/// Reference package: xUnit.
/// </summary>
/// <author>Codex</author>
/// <moderator>Tristan Brand</moderator>
public sealed class CoreBehaviorTests
{
    [Fact]
    public async Task User_ProduceTurnAsync_ReturnsTerminate_WhenExitEntered()
    {
        User user = new("Guest", new StubInputSource("/exit"));

        TurnResult result = await user.ProduceTurnAsync(Guid.NewGuid());

        Assert.Equal(TurnAction.TerminateSession, result.Action);
        Assert.Null(result.Message);
    }

    [Fact]
    public async Task User_ProduceTurnAsync_UsesTrimmedInputInMessageBody()
    {
        User user = new("Guest", new StubInputSource("  hello there  "));

        TurnResult result = await user.ProduceTurnAsync(Guid.NewGuid());

        Assert.Equal(TurnAction.SendMessage, result.Action);
        Assert.NotNull(result.Message);
        Assert.Equal("hello there", result.Message!.Body);
    }

    [Fact]
    public async Task Chatbot_ProduceTurnAsync_UsesOpeningGreetingFirst()
    {
        Chatbot bot = CreateChatbot("Welcome");

        TurnResult result = await bot.ProduceTurnAsync(Guid.NewGuid());

        Assert.Equal(TurnAction.SendMessage, result.Action);
        Assert.Equal("Welcome", result.Message!.Body);
    }

    [Fact]
    public async Task Chatbot_ReceiveMessage_PreparesMatchedResponse()
    {
        ChatbotContext context = new()
        {
            HasSentGreeting = true
        };
        Chatbot bot = new(CreateChatbotConfig("Welcome"), CreatePromptMatcher(), context);
        ChatMessage incoming = new("hello", Guid.NewGuid(), "Guest", bot.Id);

        bot.ReceiveMessage(incoming);
        TurnResult result = await bot.ProduceTurnAsync(Guid.NewGuid());

        Assert.Equal("Hi there!", result.Message!.Body);
    }

    [Fact]
    public async Task Chatbot_ProduceTurnAsync_UsesContextUserNameInGreeting()
    {
        Chatbot bot = CreateChatbot("Hello [username]!", "Alice");

        TurnResult result = await bot.ProduceTurnAsync(Guid.NewGuid());

        Assert.Equal("Hello Alice!", result.Message!.Body);
    }

    [Fact]
    public void PromptMatcher_HelpIntent_ReturnsConfiguredHelpItems()
    {
        PromptMatcher matcher = CreatePromptMatcher();

        string result = matcher.MatchResponse("help");

        Assert.Contains("Help", result);
        Assert.Contains("- Ask", result);
    }

    [Fact]
    public async Task Session_RunAsync_PostsMessageAndDisconnectsParticipants()
    {
        RecordingOutputSink output = new();
        ScriptedHost sender = new("Bot",
        [
            new TurnResult(TurnAction.SendMessage, new ChatMessage("hello", Guid.NewGuid(), "Bot", Guid.NewGuid())),
            new TurnResult(TurnAction.TerminateSession)
        ]);
        ScriptedHost receiver = new("Guest", []);

        Session session = new(output, sender, receiver);

        await session.RunAsync();

        Assert.Single(output.PostedMessages);
        Assert.Single(receiver.ReceivedMessages);
        Assert.Equal(Host.ConnectionStatus.DISCONNECTED, sender.Status);
        Assert.Equal(Host.ConnectionStatus.DISCONNECTED, receiver.Status);
    }

    [Fact]
    public async Task Session_RunAsync_Throws_WhenSendMessageHasNullPayload()
    {
        RecordingOutputSink output = new();
        ScriptedHost sender = new("Bot", [new TurnResult(TurnAction.SendMessage, null)]);
        ScriptedHost receiver = new("Guest", []);
        Session session = new(output, sender, receiver);

        await Assert.ThrowsAsync<InvalidOperationException>(() => session.RunAsync());
    }

    [Fact]
    public async Task RuntimeStyleConversation_GreetingPrompt_ReturnsKnownIntentResponse()
    {
        PromptMatcher matcher = CreatePromptMatcher();
        Chatbot bot = new(CreateChatbotConfig("Welcome"), matcher, new ChatbotContext());
        RecordingOutputSink output = new();
        QueuedInputSource input = new("hello", "/exit");
        User user = new("Guest", input);
        Session session = new(output, bot, user);

        await session.RunAsync();

        Assert.Contains(output.PostedMessages, m => m.Body == "Welcome");
        Assert.Contains(output.PostedMessages, m => m.Body == "hello");
        Assert.Contains(output.PostedMessages, m => m.Body == "Hi there!");
    }

    [Fact]
    public async Task RuntimeStyleConversation_LongPrompt_DoesNotThrow_AndRecordsHistory()
    {
        string longInput =
            "Hey CYSA, I am testing a very long input string that should move through the core " +
            "session and prompt matcher without throwing an exception even when the UI later needs " +
            "to wrap or render it across multiple lines inside the message cards.";

        PromptMatcher matcher = CreatePromptMatcher();
        Chatbot bot = new(CreateChatbotConfig("Welcome"), matcher, new ChatbotContext());
        RecordingOutputSink output = new();
        QueuedInputSource input = new(longInput, "/exit");
        User user = new("Guest", input);
        Session session = new(output, bot, user);

        await session.RunAsync();

        IReadOnlyList<ChatMessage> history = session.GetHistorySnapshot();

        Assert.Contains(history, m => m.Body == longInput);
        Assert.Contains(output.PostedMessages, m => m.Body == "Fallback");
        Assert.True(history.Count >= 3);
    }

    private static ChatbotConfig CreateChatbotConfig(string openingGreeting)
    {
        return new ChatbotConfig
        {
            Bot = new BotConfig
            {
                Name = "HelperBot",
                Version = "1.0",
                Purpose = "assist"
            },
            Messages = new MessagesConfig
            {
                OpeningGreeting = openingGreeting,
                Introduction = "Intro",
                HelpHeader = "Help",
                HelpItems = ["Ask"],
                Fallback = ["Fallback"],
                Farewell = ["Bye"]
            },
            UiText = new UiTextConfig
            {
                InputPromptLabel = "You:",
                InputSectionTitle = "Your turn",
                TypingLabel = "Typing",
                EmptyChatText = "Start chatting..."
            }
        };
    }

    private static PromptMatcher CreatePromptMatcher()
    {
        ChatbotConfig chatbotConfig = CreateChatbotConfig("Welcome");

        PromptConfig config = new()
        {
            Intents =
            [
                new PromptIntent
                {
                    Name = "Greeting",
                    Priority = 1,
                    Patterns = ["^hello$"],
                    Responses = ["Hi there!"]
                },
                new PromptIntent
                {
                    Name = "Help",
                    Priority = 2,
                    Patterns = ["^help$"],
                    Responses = [],
                    Action = "GetHelp"
                },
                new PromptIntent
                {
                    Name = "Fallback",
                    Priority = 99,
                    Patterns = [],
                    Responses = ["Fallback"]
                }
            ]
        };

        return new PromptMatcher(
            config,
            chatbotConfig,
            new FakeClock(),
            new FakeRandomProvider());
    }

    private static Chatbot CreateChatbot(string openingGreeting, string userName = "Guest")
    {
        ChatbotContext context = new()
        {
            UserName = userName
        };

        return new Chatbot(
            CreateChatbotConfig(openingGreeting),
            CreatePromptMatcher(),
            context);
    }

    private sealed class StubInputSource(string? value) : IUserInputSource
    {
        public Task<string?> ReadInputAsync(CancellationToken ct = default) => Task.FromResult(value);
    }

    private sealed class QueuedInputSource(params string[] values) : IUserInputSource
    {
        private readonly Queue<string> _values = new(values);

        public Task<string?> ReadInputAsync(CancellationToken ct = default)
        {
            string? next = _values.Count > 0 ? _values.Dequeue() : "/exit";
            return Task.FromResult<string?>(next);
        }
    }

    private sealed class RecordingOutputSink : IOutputSink
    {
        public List<ConversationUpdate> Updates { get; } = [];
        public List<ChatMessage> PostedMessages { get; } = [];
        public int InitializeCalls { get; private set; }

        public Task InitializeAsync(CancellationToken ct = default)
        {
            InitializeCalls++;
            return Task.CompletedTask;
        }

        public Task PostConversationUpdateAsync(ConversationUpdate update, CancellationToken ct = default)
        {
            Updates.Add(update);
            PostedMessages.Add(update.LatestMessage);
            return Task.CompletedTask;
        }

        public Task WriteTextAsync(string text, CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class ScriptedHost(string name, IReadOnlyList<TurnResult> turns) : Host(name)
    {
        private readonly Queue<TurnResult> _turns = new(turns);

        public List<ChatMessage> ReceivedMessages { get; } = [];

        public override Task<TurnResult> ProduceTurnAsync(Guid dest_id, CancellationToken ct = default)
        {
            if (_turns.Count == 0)
                return Task.FromResult(new TurnResult(TurnAction.TerminateSession));

            TurnResult turn = _turns.Dequeue();
            return Task.FromResult(turn);
        }

        public override void ReceiveMessage(ChatMessage msg)
        {
            ReceivedMessages.Add(msg);
        }
    }

    private sealed class FakeClock : IClock
    {
        public DateTime Now { get; init; } = new(2026, 3, 20, 9, 30, 0);
    }

    private sealed class FakeRandomProvider : IRandomProvider
    {
        public int Next(int maxValue) => 0;
    }
}
