using Chatbot.Core.Config.Models;
using Chatbot.Core.Conversation.Parsing;
using Chatbot.Core.Conversation.Parsing.Tokenization;

namespace Chatbot.Tests;

/// <summary>
/// Verifies tokenizer and parser behavior.
/// </summary>
/// <remarks>
/// Uses xUnit facts for parser and tokenizer behavior. See <see href="https://xunit.net/docs/getting-started/v3/getting-started">xUnit.net getting started</see>.
/// </remarks>
/// <author>Codex</author>
public sealed class TokenizerAndParserTests
{
    [Fact]
    public void Tokenizer_preserves_contractions_and_adds_simple_singular_variants()
    {
        var tokenizer = new Tokenizer();

        var values = tokenizer
            .Tokenize("I'm worried about online scams and companies.")
            .Select(token => token.Value)
            .ToList();

        Assert.Contains("i'm", values);
        Assert.Contains("scams", values);
        Assert.Contains("scam", values);
        Assert.Contains("companies", values);
        Assert.Contains("company", values);
        Assert.DoesNotContain("i", values);
        Assert.DoesNotContain("m", values);
    }

    [Fact]
    public void Prompt_tokenizer_matches_multi_word_aliases_with_longest_match()
    {
        var tokenizer = new PromptTokenizer(new KeywordConfig
        {
            Keywords =
            [
                new KeywordDefinition
                {
                    Text = "thanks",
                    Aliases = ["thank you", "thank you so much"],
                    Category = "SmallTalk",
                    MatchRole = "ConversationControl",
                    Links =
                    [
                        new KeywordResponseLink
                        {
                            ResponseId = "smalltalk_gratitude",
                            Weight = 7
                        }
                    ]
                }
            ]
        });

        var tokens = tokenizer.Tokenize("Thank you so much for the help.");

        var gratitude = Assert.Single(tokens, token => token.Links.Count > 0);
        Assert.Equal("thank you so much", gratitude.Value);
        Assert.Equal(TokenKind.Phrase, gratitude.Kind);
        Assert.Equal("SmallTalk", gratitude.Category);
        Assert.Equal("ConversationControl", gratitude.MatchRole);
        Assert.Equal(0, gratitude.StartIndex);
        Assert.Equal(4, gratitude.Length);
        Assert.Equal("smalltalk_gratitude", gratitude.Links.Single().ResponseId);
    }

    [Fact]
    public void Prompt_tokenizer_normalizes_hyphenated_phrases_and_plurals()
    {
        var tokenizer = new PromptTokenizer(new KeywordConfig
        {
            Keywords =
            [
                new KeywordDefinition
                {
                    Text = "public wifi",
                    Aliases = ["public wi-fi"],
                    Category = "NetworkSafety",
                    MatchRole = "TopicEvidence",
                    Links =
                    [
                        new KeywordResponseLink
                        {
                            ResponseId = "public_wifi",
                            Weight = 6
                        }
                    ]
                },
                new KeywordDefinition
                {
                    Text = "backup code",
                    Aliases = ["backup codes"],
                    Category = "MultiFactorAuthentication",
                    MatchRole = "TopicEvidence",
                    Links =
                    [
                        new KeywordResponseLink
                        {
                            ResponseId = "mfa_setup",
                            Weight = 4
                        }
                    ]
                }
            ]
        });

        var tokens = tokenizer.Tokenize("Are public Wi-Fi networks safe if I need my backup codes?");

        Assert.Contains(tokens, token =>
            token.Value == "public wi fi" &&
            token.Kind == TokenKind.Phrase &&
            token.Links.Any(link => link.ResponseId == "public_wifi"));

        Assert.Contains(tokens, token =>
            token.Value == "backup code" &&
            token.Kind == TokenKind.Phrase &&
            token.Links.Any(link => link.ResponseId == "mfa_setup"));
    }

    [Fact]
    public void Prompt_tokenizer_matches_single_word_keywords_and_aliases()
    {
        var tokenizer = new PromptTokenizer(new KeywordConfig
        {
            Keywords =
            [
                new KeywordDefinition
                {
                    Text = "scam",
                    Aliases = ["fraud"],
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
        });

        var keywordTokens = tokenizer.Tokenize("This looks like a scam.");
        var aliasTokens = tokenizer.Tokenize("This looks like fraud.");

        var keyword = Assert.Single(keywordTokens, token => token.Links.Count > 0);
        var alias = Assert.Single(aliasTokens, token => token.Links.Count > 0);

        Assert.Equal("scam", keyword.Value);
        Assert.Equal("fraud", alias.Value);
        Assert.Equal(TokenKind.Keyword, keyword.Kind);
        Assert.Equal(TokenKind.Keyword, alias.Kind);
        Assert.Equal("scam_messages", keyword.Links.Single().ResponseId);
        Assert.Equal("scam_messages", alias.Links.Single().ResponseId);
    }

    [Fact]
    public void Parser_scores_responses_from_prompt_token_links_and_plural_variants()
    {
        var parser = BuildParser();

        var context = parser.Parse("I'm worried about online scams.");

        Assert.Equal(6, context.ResponseScores["scam_messages"]);
        Assert.Equal(3, context.SentimentScores["Worried"]);
        Assert.Empty(context.ConversationFlow.ExtractedMemory);
    }

    [Fact]
    public void Parser_scores_responses_from_multi_word_alias_tokens()
    {
        var parser = BuildParser();

        var context = parser.Parse("How do I set up two factor authentication?");

        Assert.Equal(5, context.ResponseScores["mfa_setup"]);
    }

    [Fact]
    public void Parser_scores_responses_from_single_word_alias_tokens()
    {
        var parser = BuildParser();

        var context = parser.Parse("I think this message is fraud.");

        Assert.Equal(6, context.ResponseScores["scam_messages"]);
    }

    [Fact]
    public void Parser_scores_multiple_phrase_aliases_in_one_prompt()
    {
        var parser = BuildParser();

        var context = parser.Parse("Can I use public Wi-Fi if I need my backup codes?");

        Assert.Equal(6, context.ResponseScores["public_wifi"]);
        Assert.Equal(4, context.ResponseScores["mfa_setup"]);
    }

    [Fact]
    public void Parser_scores_smalltalk_from_longest_phrase_tokens()
    {
        var parser = BuildParser();

        var context = parser.Parse("Thank you so much.");

        Assert.Equal(7, context.ResponseScores["smalltalk_gratitude"]);
    }

    [Fact]
    public void Parser_sets_conversation_flow_flags_and_extracts_memory()
    {
        var parser = BuildParser();

        var context = parser.Parse("My name is Tristan. I use Gmail. What should I do next?");

        Assert.True(context.ConversationFlow.IsHelpRequest);
        Assert.True(context.ConversationFlow.IsFollowUp);
        Assert.Equal("Tristan", context.ConversationFlow.ExtractedMemory["UserName"]);
        Assert.Equal("Gmail", context.ConversationFlow.ExtractedMemory["EmailProvider"]);
    }

    [Fact]
    public void Parser_recognizes_affirmative_and_negative_prompts()
    {
        var parser = BuildParser();

        var yes = parser.Parse("Yes please");
        var no = parser.Parse("No, not now");

        Assert.True(yes.ConversationFlow.IsAffirmative);
        Assert.False(yes.ConversationFlow.IsNegative);
        Assert.True(no.ConversationFlow.IsNegative);
    }

    [Fact]
    public void Parser_recognizes_memory_summary_requests()
    {
        var parser = BuildParser();

        var context = parser.Parse("What do you know about me?");

        Assert.True(context.ConversationFlow.IsMemorySummaryRequest);
    }

    private static PromptParser BuildParser()
    {
        var keywordConfig = new KeywordConfig
        {
            Keywords =
            [
                new KeywordDefinition
                {
                    Text = "scam",
                    Aliases = ["fraud"],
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
                },
                new KeywordDefinition
                {
                    Text = "2fa",
                    Aliases = ["two factor authentication"],
                    Category = "MultiFactorAuthentication",
                    MatchRole = "TopicEvidence",
                    Links =
                    [
                        new KeywordResponseLink
                        {
                            ResponseId = "mfa_setup",
                            Weight = 5
                        }
                    ]
                },
                new KeywordDefinition
                {
                    Text = "thanks",
                    Aliases = ["thank you", "thank you so much"],
                    Category = "SmallTalk",
                    MatchRole = "ConversationControl",
                    Links =
                    [
                        new KeywordResponseLink
                        {
                            ResponseId = "smalltalk_gratitude",
                            Weight = 7
                        }
                    ]
                },
                new KeywordDefinition
                {
                    Text = "public wifi",
                    Aliases = ["public wi-fi"],
                    Category = "NetworkSafety",
                    MatchRole = "TopicEvidence",
                    Links =
                    [
                        new KeywordResponseLink
                        {
                            ResponseId = "public_wifi",
                            Weight = 6
                        }
                    ]
                },
                new KeywordDefinition
                {
                    Text = "backup code",
                    Aliases = ["backup codes"],
                    Category = "MultiFactorAuthentication",
                    MatchRole = "TopicEvidence",
                    Links =
                    [
                        new KeywordResponseLink
                        {
                            ResponseId = "mfa_setup",
                            Weight = 4
                        }
                    ]
                }
            ]
        };

        return new PromptParser(
            new PromptTokenizer(keywordConfig),
            TestConfigs.SentimentConfig(),
            TestConfigs.ConversationFlowConfig());
    }
}
