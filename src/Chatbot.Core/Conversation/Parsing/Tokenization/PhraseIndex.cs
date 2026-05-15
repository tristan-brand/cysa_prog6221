using Chatbot.Core.Config.Models;

namespace Chatbot.Core.Conversation.Parsing.Tokenization;

/// <summary>
/// Indexes configured keyword and alias phrases by first word for efficient prompt scanning.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class PhraseIndex
{
    private readonly Dictionary<string, IReadOnlyList<PhraseCandidate>> _candidatesByFirstWord;

    public PhraseIndex(KeywordConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        _candidatesByFirstWord = BuildIndex(config);
    }

    public IReadOnlyList<PhraseCandidate> GetCandidates(string firstWord)
    {
        return _candidatesByFirstWord.TryGetValue(firstWord, out IReadOnlyList<PhraseCandidate>? candidates)
            ? candidates
            : [];
    }

    private static Dictionary<string, IReadOnlyList<PhraseCandidate>> BuildIndex(KeywordConfig config)
    {
        var grouped = new Dictionary<string, List<PhraseCandidate>>(StringComparer.OrdinalIgnoreCase);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (KeywordDefinition keyword in config.Keywords)
        {
            foreach (string phrase in GetConfiguredPhrases(keyword))
            {
                IReadOnlyList<string> words = TextNormalizer.NormalizeToWords(phrase);

                if (words.Count == 0)
                    continue;

                string normalizedPhrase = string.Join(' ', words);
                string dedupeKey = $"{normalizedPhrase}|{string.Join(',', keyword.Links.Select(link => link.ResponseId))}";

                // Aliases can normalize to the same phrase; keep one candidate per phrase/response set.
                if (!seen.Add(dedupeKey))
                    continue;

                var candidate = new PhraseCandidate(
                    normalizedPhrase,
                    words,
                    keyword.Category,
                    keyword.MatchRole,
                    keyword.Links);

                string firstWord = candidate.Words[0];

                if (!grouped.TryGetValue(firstWord, out List<PhraseCandidate>? bucket))
                {
                    bucket = [];
                    grouped[firstWord] = bucket;
                }

                bucket.Add(candidate);
            }
        }

        return grouped.ToDictionary(
            pair => pair.Key,
            pair => (IReadOnlyList<PhraseCandidate>)pair.Value
                // Prefer longer configured phrases so "password reset" beats "password".
                .OrderByDescending(candidate => candidate.Length)
                .ThenBy(candidate => candidate.Value, StringComparer.OrdinalIgnoreCase)
                .ToList(),
            StringComparer.OrdinalIgnoreCase);
    }

    private static IEnumerable<string> GetConfiguredPhrases(KeywordDefinition keyword)
    {
        if (!string.IsNullOrWhiteSpace(keyword.Text))
        {
            yield return keyword.Text;
        }

        foreach (string alias in keyword.Aliases)
        {
            if (!string.IsNullOrWhiteSpace(alias))
            {
                yield return alias;
            }
        }
    }
}
