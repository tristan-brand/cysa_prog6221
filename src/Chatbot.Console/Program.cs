using Chatbot.Core.Config.Loading;
using Chatbot.Core.Config.Models;
using Chatbot.Core.Config.Validation;
using Chatbot.Core.Conversation.Composition;
using Chatbot.Core.Conversation.Context;
using Chatbot.Core.Conversation.Parsing;
using Chatbot.Core.Conversation.Parsing.Tokenization;
using Chatbot.Core.Services;

namespace Chatbot.Console;

/// <summary>
/// Development and testing console entry point for exercising the chatbot runtime without a production UI.
/// </summary>
/// <remarks>
/// This console host is intentionally documented as a development/testing environment only.
/// It is useful for quick runtime checks and parser/composer debugging before publishing a UI host.
/// </remarks>
/// <author>Tristan Brand</author>
internal static class Program
{
    private const string ConfigDirectory = "Config/Data";

    private static int Main()
    {
        try
        {
            var runtime = BuildRuntime();

            System.Console.WriteLine("Chatbot.Console");
            System.Console.WriteLine("Type /exit to quit.");
            System.Console.WriteLine();

            while (true)
            {
                System.Console.Write("you > ");
                string? input = System.Console.ReadLine();

                if (input is null || input.Equals("/exit", StringComparison.OrdinalIgnoreCase))
                    return 0;

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                string response = runtime.Respond(input);
                System.Console.WriteLine("bot > " + response.Replace(Environment.NewLine, Environment.NewLine + "      "));
                System.Console.WriteLine();
            }
        }
        catch (FileNotFoundException ex)
        {
            System.Console.Error.WriteLine($"Missing file: {ex.FileName}");
            return 2;
        }
        catch (InvalidOperationException ex)
        {
            System.Console.Error.WriteLine($"Invalid configuration or runtime state: {ex.Message}");
            return 3;
        }
        catch (Exception ex)
        {
            System.Console.Error.WriteLine($"Fatal error: {ex.Message}");
            return 1;
        }
    }

    private static ConsoleChatRuntime BuildRuntime()
    {
        var loader = new ConfigLoader(AppContext.BaseDirectory);

        var chatbotConfig = Load<ChatbotConfig>(loader, ConfigNames.ChatbotConfig);
        var responseConfig = Load<ResponseConfig>(loader, ConfigNames.ResponseConfig);
        var keywordConfig = Load<KeywordConfig>(loader, ConfigNames.KeywordConfig);
        var sentimentConfig = Load<SentimentConfig>(loader, ConfigNames.SentimentConfig);
        var toneConfig = Load<ToneConfig>(loader, ConfigNames.ToneConfig);
        var flowConfig = Load<ConversationFlowConfig>(loader, ConfigNames.ConversationFlowConfig);

        new ChatbotConfigValidator().Validate(chatbotConfig);

        var parser = new PromptParser(
            new PromptTokenizer(keywordConfig),
            sentimentConfig,
            flowConfig
        );
        var composer = new ResponseComposer(
            responseConfig,
            sentimentConfig,
            toneConfig,
            flowConfig,
            new SystemRandomProvider());

        return new ConsoleChatRuntime(parser, composer, new ChatbotContext());
    }

    private static T Load<T>(ConfigLoader loader, string configName) where T : class
    {
        return loader.LoadConfig<T>($"{ConfigDirectory}/{configName}.json", configName);
    }

    private sealed class ConsoleChatRuntime(
        PromptParser parser,
        ResponseComposer composer,
        ChatbotContext context)
    {
        public string Respond(string input)
        {
            context.LastUserMessage = input;

            var promptContext = parser.Parse(input);
            context.Sync(promptContext.ConversationFlow.ExtractedMemory);

            return composer.ComposeResponse(promptContext, context);
        }
    }
}
