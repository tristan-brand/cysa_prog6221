using Chatbot.Core.Config.Models;

namespace Chatbot.Core.Conversation.Parsing.Tokenization;

/// <summary>
/// Tokenizes user prompts into typed evidence tokens using configured keywords and aliases.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class PromptTokenizer
{
    private readonly PhraseIndex _phraseIndex;

    public PromptTokenizer(KeywordConfig keywordConfig)
    {
        _phraseIndex = new PhraseIndex(keywordConfig);
    }

    public IReadOnlyList<PromptToken> Tokenize(string input)
    {
        IReadOnlyList<string> words = TextNormalizer.NormalizeToWords(input);

        if (words.Count == 0)
            return [];

        var tokens = new List<PromptToken>();
        int index = 0;

        while (index < words.Count)
        {
            if (TryMatchPhrase(words, index, out PhraseCandidate? candidate) && candidate is not null)
            {
                // Phrase candidates are ordered longest-first, so this consumes the most specific match.
                tokens.Add(new PromptToken(
                    candidate.Value,
                    candidate.TokenKind,
                    candidate.Category,
                    candidate.MatchRole,
                    candidate.Links,
                    index,
                    candidate.Length));

                index += candidate.Length;
                continue;
            }

            tokens.Add(PromptToken.Lexical(words[index], index));
            index++;
        }

        return tokens;
    }

    private bool TryMatchPhrase(
        IReadOnlyList<string> words,
        int startIndex,
        out PhraseCandidate? candidate)
    {
        foreach (PhraseCandidate current in _phraseIndex.GetCandidates(words[startIndex]))
        {
            if (PhraseMatches(words, startIndex, current))
            {
                candidate = current;
                return true;
            }
        }

        candidate = null;
        return false;
    }

    private static bool PhraseMatches(
        IReadOnlyList<string> words,
        int startIndex,
        PhraseCandidate candidate)
    {
        if (startIndex + candidate.Length > words.Count)
            return false;

        for (int offset = 0; offset < candidate.Length; offset++)
        {
            if (!string.Equals(
                words[startIndex + offset],
                candidate.Words[offset],
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }
}
