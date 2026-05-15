using Chatbot.Core.Config.Models;
using Chatbot.Core.Contracts;
using Chatbot.Core.Conversation.Composition;
using Chatbot.Core.Conversation.Context;
using Chatbot.Core.Conversation.Engine;
using Chatbot.Core.Conversation.Parsing;
using Chatbot.Core.Conversation.Parsing.Tokenization;
using Chatbot.Core.Structs;

namespace Chatbot.Tests;

/// <summary>
/// Verifies conversation engine behavior.
/// </summary>
/// <remarks>
/// Uses xUnit facts for asynchronous conversation engine behavior.
/// See <see href="https://xunit.net/docs/getting-started/v3/getting-started">xUnit.net getting started</see>.
/// </remarks>
/// <author>Codex</author>
public sealed class ConversationEngineTests
{
    [Fact]
    public async Task User_trims_input_and_creates_message_for_destination()
    {
        var destination = Guid.NewGuid();
        var user = new User("Tristan", new QueuedInputSource("  hello bot  "));

        var turn = await user.ProduceTurnAsync(destination);

        Assert.Equal(TurnAction.SendMessage, turn.Action);
        Assert.NotNull(turn.Message);
        Assert.Equal("hello bot", turn.Message.Body);
        Assert.Equal(destination, turn.Message.DestId);
    }

    [Fact]
    public async Task User_exit_command_terminates_session()
    {
        var user = new User("Tristan", new QueuedInputSource("/exit"));

        var turn = await user.ProduceTurnAsync(Guid.NewGuid());

        Assert.Equal(TurnAction.TerminateSession, turn.Action);
        Assert.Null(turn.Message);
    }

    [Fact]
    public async Task Bot_sends_greeting_before_any_parsed_response()
    {
        var context = new ChatbotContext
        {
            UserName = "Tristan"
        };
        var bot = BuildBot(context);

        var turn = await bot.ProduceTurnAsync(Guid.NewGuid());

        Assert.Equal(TurnAction.SendMessage, turn.Action);
        Assert.Equal("Hello Tristan!", turn.Message!.Body);
        Assert.True(context.HasSentGreeting);
    }

    [Fact]
    public async Task Bot_receives_user_message_and_prepares_composed_response()
    {
        var context = new ChatbotContext
        {
            HasSentGreeting = true
        };
        var bot = BuildBot(context);
        var incoming = new ChatMessage("I am worried about scams", Guid.NewGuid(), "User", bot.Id);

        bot.ReceiveMessage(incoming);
        var turn = await bot.ProduceTurnAsync(incoming.SourceId);

        Assert.Equal("I am worried about scams", context.LastUserMessage);
        Assert.Equal(TurnAction.SendMessage, turn.Action);
        Assert.Contains("I know this can feel stressful.", turn.Message!.Body);
        Assert.Contains("scam safety", context.LastTopic);
    }

    [Fact]
    public async Task Session_posts_messages_and_disconnects_hosts_when_host_terminates()
    {
        var receiver = new ScriptedHost("Receiver", new TurnResult(TurnAction.TerminateSession));
        var message = new ChatMessage("hello", Guid.NewGuid(), "Sender", receiver.Id);
        var sender = new ScriptedHost("Sender", new TurnResult(TurnAction.SendMessage, message));
        var output = new RecordingOutputSink();
        var session = new Session(output, sender, receiver);

        await session.RunAsync();

        Assert.True(output.InitializeCalled);
        Assert.Single(output.Updates);
        Assert.Single(receiver.ReceivedMessages);
        Assert.Equal("hello", output.Updates[0].LatestMessage.Body);
        Assert.Equal(Host.ConnectionStatus.DISCONNECTED, sender.Status);
        Assert.Equal(Host.ConnectionStatus.DISCONNECTED, receiver.Status);
    }

    [Fact]
    public async Task Session_rejects_send_message_turn_without_message()
    {
        var sender = new ScriptedHost("Sender", new TurnResult(TurnAction.SendMessage));
        var receiver = new ScriptedHost("Receiver");
        var session = new Session(new RecordingOutputSink(), sender, receiver);

        await Assert.ThrowsAsync<InvalidOperationException>(() => session.RunAsync());

        Assert.Equal(Host.ConnectionStatus.DISCONNECTED, sender.Status);
        Assert.Equal(Host.ConnectionStatus.DISCONNECTED, receiver.Status);
    }

    private static Bot BuildBot(ChatbotContext context)
    {
        var responseConfig = new ResponseConfig
        {
            SystemMessages = new SystemMessagesConfig
            {
                OpeningGreeting = "Hello [username]!",
                Fallback = ["Fallback response."]
            },
            Responses =
            [
                new ResponseDefinition
                {
                    Id = "scam_messages",
                    Intent = "ScamAwareness",
                    Title = "scam safety",
                    Header = "For scam safety:",
                    Body = ["Check the sender.", "Avoid suspicious links."],
                    Priority = 1,
                    RequiresActionOffer = false,
                    MemoryKey = "ScamAwareness:scam_messages"
                }
            ]
        };

        var keywordConfig = new KeywordConfig
        {
            Keywords =
            [
                new KeywordDefinition
                {
                    Text = "scam",
                    Aliases = ["scams"],
                    Category = "ScamAwareness",
                    MatchRole = "TopicEvidence",
                    Links =
                    [
                        new KeywordResponseLink
                        {
                            ResponseId = "scam_messages",
                            Weight = 6
                        }
                    ]
                }
            ]
        };

        var parser = new PromptParser(
            new PromptTokenizer(keywordConfig),
            TestConfigs.SentimentConfig(),
            TestConfigs.ConversationFlowConfig());

        var composer = new ResponseComposer(
            responseConfig,
            TestConfigs.SentimentConfig(),
            TestConfigs.ToneConfig(),
            TestConfigs.ConversationFlowConfig(),
            new FixedRandomProvider());

        return new Bot(TestConfigs.ChatbotConfig(), responseConfig, parser, composer, context);
    }
}
