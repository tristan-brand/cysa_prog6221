# Configuration And Response Mapping

Part 2 relies heavily on JSON configuration. The code loads configuration into typed models and then uses those models to tokenize prompts, score response candidates, compose answers, and render UI text.

## Core Configuration Files

Location:

```text
src/Chatbot.Core/Config/Data
```

Files:

- `ChatbotConfig.json`
- `KeywordConfig.json`
- `ResponseConfig.json`
- `SentimentConfig.json`
- `ToneConfig.json`
- `ConversationFlowConfig.json`

## Host Configuration Files

Each UI host has app/display configuration where required:

- `src/Chatbot.Tui/appsettings.json`
- `src/Chatbot.Tui/Config/Data/DisplayConfig.json`
- `src/Chatbot.Wpf/appsettings.json`
- `src/Chatbot.Wpf/Config/Data/DisplayConfig.json`
- `src/Chatbot.Avalonia/appsettings.json`
- `src/Chatbot.Avalonia/Config/Data/DisplayConfig.json`

## KeywordConfig

Model:

```text
KeywordConfig
 -> List<KeywordDefinition>
```

Each `KeywordDefinition` has:

- `text`
- `aliases`
- `category`
- `links`
- `matchRole`

Each `KeywordResponseLink` has:

- `responseId`
- `weight`

This is the main response-mapping layer. A configured keyword or alias does not directly contain text to show the user. It points to one or more response ids with weights. The parser adds those weights to `PromptContext.ResponseScores`.

Example concept:

```text
"otp" or "one-time code"
 -> responseId: "otp_codes"
 -> weight: 5
```

## ResponseConfig

Model:

```text
ResponseConfig
 -> SystemMessagesConfig
 -> List<ResponseDefinition>
```

Each `ResponseDefinition` contains:

- `id`
- `intent`
- `title`
- `header`
- `body`
- `priority`
- `requiresActionOffer`
- `actionPrompt`
- `memoryKey`

The response id must match ids referenced by `KeywordConfig.links`. Tests verify that shipped keyword links point to existing response ids.

## Response Candidate Selection

Candidate selection happens in `ResponseComposer.GetCandidates()`.

The process is:

1. Read `PromptContext.ResponseScores`.
2. Resolve each scored response id against `ResponseConfig.Responses`.
3. Ignore ids that do not resolve to a configured response.
4. Sort by score descending.
5. Use `ResponseDefinition.Priority` as the deterministic tie-breaker.

The selected top candidate becomes the primary response.

## Composite Responses

Composite response behavior is configured in `ConversationFlowConfig.CompositeResponse`.

Fields:

- `enabled`
- `maximumResponses`
- `minimumScore`
- `secondaryResponseMinimumScore`
- `secondaryWithinTopScore`

Current implementation:

- if composite responses are disabled, only the primary response is used
- secondary responses are selected from candidates after the primary
- a secondary must meet `secondaryResponseMinimumScore`
- a secondary must be within `secondaryWithinTopScore` points of the top score
- at most `maximumResponses - 1` secondaries are included

Known limitation:

The beta report found that composite responses can under-fire for high-risk multi-topic prompts and over-fire for some simple prompts. This is a scoring/tuning issue to carry into the next development pass.

## ToneConfig

`ToneConfig` controls tone-aware response text.

It contains:

- `defaultTone`
- `toneOpeners`
- `templates`

`ResponseComposer` uses this config to select:

- a sentiment-specific opener
- a named template such as `ProblemAcknowledged`, `ActionSteps`, `FollowUpActionSteps`, `ConsentAccepted`, or `ConsentDeclined`

If a sentiment-specific template is missing, the composer falls back to the default tone.

## ConversationFlowConfig

`ConversationFlowConfig` controls conversational intent that is not simply keyword-topic mapping.

It contains phrase lists for:

- problem disclosure
- help request
- affirmative response
- negative response
- follow-up
- memory summary request

It also contains:

- memory extraction regex patterns
- pending issue settings
- composite response settings

Memory extraction currently stores captured values in `ConversationContext.ExtractedMemory`, then syncs them into `ChatbotContext`.

