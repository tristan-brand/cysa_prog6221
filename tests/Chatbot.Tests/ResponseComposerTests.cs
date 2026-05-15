using Chatbot.Core.Conversation.Composition;
using Chatbot.Core.Conversation.Context;

namespace Chatbot.Tests;

/// <summary>
/// Verifies response composer behavior.
/// </summary>
/// <remarks>
/// Uses xUnit facts for response composition behavior. See <see href="https://xunit.net/docs/getting-started/v3/getting-started">xUnit.net getting started</see>.
/// </remarks>
/// <author>Codex</author>
public sealed class ResponseComposerTests
{
    [Fact]
    public void Problem_disclosure_returns_consent_prompt_and_marks_pending_action()
    {
        var composer = BuildComposer();
        var chatbotContext = new ChatbotContext();
        var promptContext = new PromptContext
        {
            ResponseScores = { ["incident_response"] = 8 },
            SentimentScores = { ["Worried"] = 3 },
            ConversationFlow =
            {
                IsProblemDisclosure = true
            }
        };

        var response = composer.ComposeResponse(promptContext, chatbotContext);

        Assert.Contains("I know account compromise can feel stressful.", response);
        Assert.Contains("Would you like immediate steps for account compromise?", response);
        Assert.True(chatbotContext.AwaitingActionConsent);
        Assert.Equal("incident_response", chatbotContext.PendingResponseId);
    }

    [Fact]
    public void Affirmative_response_to_pending_action_returns_full_action_body_and_clears_pending_action()
    {
        var composer = BuildComposer();
        var chatbotContext = new ChatbotContext
        {
            AwaitingActionConsent = true,
            PendingResponseId = "incident_response",
            PendingActionPrompt = "Would you like immediate steps for account compromise?"
        };
        var promptContext = new PromptContext
        {
            SentimentScores = { ["Worried"] = 3 },
            ConversationFlow =
            {
                IsAffirmative = true
            }
        };

        var response = composer.ComposeResponse(promptContext, chatbotContext);

        Assert.Contains("Good call. Here are the immediate steps.", response);
        Assert.Contains("- Change the password from a clean device.", response);
        Assert.Contains("- Enable multi-factor authentication.", response);
        Assert.False(chatbotContext.AwaitingActionConsent);
        Assert.Null(chatbotContext.PendingResponseId);
        Assert.Null(chatbotContext.PendingActionPrompt);
    }

    [Fact]
    public void Help_request_combines_primary_and_close_secondary_response()
    {
        var composer = BuildComposer();
        var chatbotContext = new ChatbotContext();
        var promptContext = new PromptContext
        {
            ResponseScores =
            {
                ["incident_response"] = 8,
                ["password_reset"] = 6
            },
            ConversationFlow =
            {
                IsHelpRequest = true
            }
        };

        var response = composer.ComposeResponse(promptContext, chatbotContext);

        Assert.Contains("Start with these steps.", response);
        Assert.Contains("- Change the password from a clean device.", response);
        Assert.Contains("For password resets:", response);
        Assert.Equal("IncidentResponse", chatbotContext.LastIntent);
        Assert.Equal(new[] { "incident_response", "password_reset" }, chatbotContext.LastResponseIds);
    }

    [Fact]
    public void No_candidates_returns_configured_fallback()
    {
        var composer = BuildComposer();

        var response = composer.ComposeResponse(new PromptContext(), new ChatbotContext());

        Assert.Equal("Fallback response.", response);
    }

    [Fact]
    public void No_candidates_with_user_name_memory_acknowledges_name()
    {
        var composer = BuildComposer();
        var chatbotContext = new ChatbotContext();
        var promptContext = new PromptContext
        {
            ConversationFlow =
            {
                ExtractedMemory =
                {
                    ["UserName"] = "Tristan"
                }
            }
        };

        var response = composer.ComposeResponse(promptContext, chatbotContext);

        Assert.Equal("Nice to meet you, Tristan. I'll remember your name.", response);
        Assert.Equal("Tristan", chatbotContext.UserName);
        Assert.Equal("MemoryUpdate", chatbotContext.LastIntent);
        Assert.Equal("user information", chatbotContext.LastTopic);
    }

    [Fact]
    public void No_candidates_with_email_provider_memory_acknowledges_provider()
    {
        var composer = BuildComposer();
        var chatbotContext = new ChatbotContext();
        var promptContext = new PromptContext
        {
            ConversationFlow =
            {
                ExtractedMemory =
                {
                    ["EmailProvider"] = "Gmail"
                }
            }
        };

        var response = composer.ComposeResponse(promptContext, chatbotContext);

        Assert.Equal("Thanks, I'll remember that you use Gmail.", response);
        Assert.Equal("Gmail", chatbotContext.UserFacts["EmailProvider"]);
        Assert.Equal("MemoryUpdate", chatbotContext.LastIntent);
    }

    [Fact]
    public void Memory_summary_request_returns_known_user_information()
    {
        var composer = BuildComposer();
        var chatbotContext = new ChatbotContext
        {
            UserName = "Tristan",
            LastTopic = "password reset",
            MentionedTopics = ["password reset", "suspicious emails"],
            UserFacts =
            {
                ["EmailProvider"] = "Gmail",
                ["SharedCode"] = "true"
            }
        };
        var promptContext = new PromptContext
        {
            ConversationFlow =
            {
                IsMemorySummaryRequest = true
            }
        };

        var response = composer.ComposeResponse(promptContext, chatbotContext);

        Assert.Contains("Here is what I remember about you:", response);
        Assert.Contains("- Your name is Tristan.", response);
        Assert.Contains("- Email Provider: Gmail.", response);
        Assert.Contains("- Shared Code: true.", response);
        Assert.Contains("- We have talked about password reset and suspicious emails.", response);
        Assert.Contains("- The most recent topic I tracked was password reset.", response);
        Assert.Equal("MemorySummary", chatbotContext.LastIntent);
    }

    [Fact]
    public void Memory_summary_request_without_memory_explains_no_information_known_yet()
    {
        var composer = BuildComposer();
        var promptContext = new PromptContext
        {
            ConversationFlow =
            {
                IsMemorySummaryRequest = true
            }
        };

        var response = composer.ComposeResponse(promptContext, new ChatbotContext());

        Assert.Equal(
            "I don't know much about you yet. You can tell me things like your name or what cyber safety issue you are dealing with.",
            response);
    }

    [Fact]
    public void Negative_response_to_pending_action_declines_and_clears_pending_action()
    {
        var composer = BuildComposer();
        var chatbotContext = new ChatbotContext
        {
            AwaitingActionConsent = true,
            PendingResponseId = "incident_response",
            PendingActionPrompt = "Would you like immediate steps for account compromise?"
        };
        var promptContext = new PromptContext
        {
            ConversationFlow =
            {
                IsNegative = true
            }
        };

        var response = composer.ComposeResponse(promptContext, chatbotContext);

        Assert.Equal("No problem. Ask when you are ready.", response);
        Assert.False(chatbotContext.AwaitingActionConsent);
        Assert.Null(chatbotContext.PendingResponseId);
        Assert.Null(chatbotContext.PendingActionPrompt);
    }

    private static ResponseComposer BuildComposer()
    {
        return new ResponseComposer(
            TestConfigs.ResponseConfig(),
            TestConfigs.SentimentConfig(),
            TestConfigs.ToneConfig(),
            TestConfigs.ConversationFlowConfig(),
            new FixedRandomProvider());
    }
}
