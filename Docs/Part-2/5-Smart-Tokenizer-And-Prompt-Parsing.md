# Smart Tokenizer And Prompt Parsing

The smart tokenizer plan in `Docs/Documentation/6-Smart-Tokenizer-Plan.md` has mostly been implemented in the current codebase. The implementation uses configured keywords and aliases to produce evidence tokens that the parser can score.

## Implemented Classes

Location:

```text
src/Chatbot.Core/Conversation/Parsing/Tokenization
```

Implemented types:

- `TextNormalizer`
- `PromptTokenizer`
- `PhraseIndex`
- `PhraseCandidate`
- `PromptToken`
- `TokenKind`
- `Tokenizer`
- `Token`

The active parser integration uses `PromptTokenizer`, `PhraseIndex`, `PromptToken`, and `TokenKind`.

## Token Shape

`PromptToken` carries:

- `Value`
- `Kind`
- `Category`
- `MatchRole`
- `Links`
- `StartIndex`
- `Length`

`TokenKind` currently distinguishes lexical tokens from configured keyword or phrase evidence.

Lexical tokens are still emitted when no configured phrase matches. They normally have no response links, but they preserve useful normalized prompt structure for future debugging or expansion.

## Phrase Index

`PhraseIndex` is built from `KeywordConfig`.

It indexes:

- each `KeywordDefinition.Text`
- each configured alias in `KeywordDefinition.Aliases`

Each phrase is normalized with `TextNormalizer.NormalizeToWords()`. Empty phrases are skipped.

The index groups candidates by first word:

```text
"public" -> "public wi fi", "public wifi"
"two"    -> "two factor authentication", "two step verification"
"thank"  -> "thank you so much", "thank you"
```

Within each first-word bucket, candidates are sorted by:

1. length descending
2. phrase value alphabetically

This implements longest-match-wins behavior.

## Tokenization Flow

`PromptTokenizer.Tokenize()` works like this:

```text
raw input
 -> normalize to words
 -> scan left to right
 -> look up phrase candidates by current first word
 -> emit the longest matching configured phrase
 -> skip consumed words
 -> otherwise emit a lexical token
```

This means a prompt such as:

```text
how do I set up two factor authentication
```

can emit a phrase token for:

```text
two factor authentication
```

instead of treating `two`, `factor`, and `authentication` as unrelated words.

## Parser Integration

`PromptParser` receives a `PromptTokenizer` in its constructor.

Keyword scoring now happens in `EvaluateKeywords()`:

```text
tokens = tokenizer.Tokenize(userPrompt)
for each token:
  for each token.Links:
    ResponseScores[responseId] += weight
```

This matches the design rule from the smart tokenizer plan:

- tokenizer recognizes configured language evidence
- parser converts evidence into scores and flow flags
- composer builds the final response

## Sentiment Detection

Sentiment detection is still phrase-based.

`EvaluateSentiment()`:

- normalizes the raw prompt
- pads it with spaces
- checks each configured sentiment phrase as a whole phrase
- adds the configured sentiment weight when a phrase matches

`PromptContext.GetMaxSentiment()` later applies the configured minimum threshold.

Known limitation:

The beta report noted that Calm tone can fail when a single Calm phrase has lower weight than the minimum threshold. This is a tuning issue in sentiment config and threshold behavior.

## Conversation Flow Detection

`EvaluateConversationalFlow()` sets flags for:

- `IsProblemDisclosure`
- `IsHelpRequest`
- `IsAffirmative`
- `IsNegative`
- `IsFollowUp`
- `IsMemorySummaryRequest`

It also applies configured regex memory extraction patterns and stores matches in:

```text
PromptContext.ConversationFlow.ExtractedMemory
```

## Test Coverage

The current tests cover:

- contraction preservation
- simple singular variants
- multi-word alias matching
- longest-match behavior
- hyphenated phrase normalization
- plural normalization
- single-word keyword and alias matching
- parser scoring from token links
- multi-phrase scoring in one prompt
- small-talk phrase scoring
- flow flags
- memory extraction
- affirmative/negative prompts
- memory summary prompts

