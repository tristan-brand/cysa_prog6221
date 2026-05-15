# Response Composition And Memory

The current shipping response pipeline lives in:

```text
src/Chatbot.Core/Conversation/Composition/ResponseComposer.cs
```

This is separate from the in-progress `Conversation/Response` refactor, which is excluded from the current build.

## ResponseComposer Inputs

`ResponseComposer` is constructed with:

- `ResponseConfig`
- `SentimentConfig`
- `ToneConfig`
- `ConversationFlowConfig`
- `IRandomProvider`

It receives per-turn state through:

- `PromptContext`
- `ChatbotContext`

## Composition Flow

`ComposeResponse()` follows this order:

1. Select the strongest sentiment above the configured threshold.
2. If the user asked for a memory summary, return a memory summary.
3. If an action prompt is pending and the user says yes/no, resolve the pending action flow.
4. Resolve response candidates from scored response ids.
5. If the prompt is affirmative and there are no candidates, attempt follow-up context.
6. If there are no candidates but memory was extracted, acknowledge the memory update.
7. If there are no candidates and no memory, return fallback.
8. Select primary and secondary responses.
9. Build final response text.
10. Update conversation memory.

## Candidate Selection

Candidates are built from `PromptContext.ResponseScores`.

Selection rules:

- higher score wins
- lower `priority` value wins ties
- secondary responses are included only when composite response config allows them

## Response Formatting

Normal response output can include:

- tone opener
- response header
- bullet-formatted response body
- secondary response sections
- optional action prompt

`FormatBody()` formats each configured body line as:

```text
- body item
```

## Problem Disclosure And Consent

If the parser detects a problem disclosure and the primary response requires an action offer, the composer returns a `ProblemAcknowledged` template and stores pending action state:

- `AwaitingActionConsent`
- `PendingResponseId`
- `PendingActionPrompt`

If the user later responds affirmatively, the composer returns the `ConsentAccepted` template plus the same response body.

Known limitation:

The beta report noted that the immediate-steps flow currently repeats the overview body because `ResponseDefinition` does not yet have separate `immediateSteps` content. This is planned future work.

## Help Requests

If `IsHelpRequest` is true, the composer uses the `ActionSteps` template before the response body.

Known limitation:

When problem disclosure and help request occur together, the current logic can still choose the consent-offer path first. The beta report recommends skipping consent when the user explicitly asks what to do.

## Memory Handling

Memory lives in `ChatbotContext`.

Important fields:

- `UserName`
- `LastUserMessage`
- `LastIntent`
- `LastResponseId`
- `LastTopic`
- `LastSentiment`
- `LastResponseIds`
- `PendingResponseId`
- `PendingActionPrompt`
- `AwaitingActionConsent`
- `UserFacts`
- `MentionedTopics`
- `HasSentGreeting`

## Name Memory Fix

The beta report identified name memory as broken. The current implementation addresses the main issue by acknowledging extracted `UserName` memory when there are no response candidates:

```text
Nice to meet you, Tristan. I'll remember your name.
```

`ChatbotContext.UpdateUserName()` stores the trimmed name.

Remaining related limitation:

Greeting and name capture in one sentence, such as `Hi CYSA, im Willie`, still needs safer pattern expansion.

## Memory Summary

When the parser detects a memory summary request, `ComposeMemorySummary()` returns remembered facts such as:

- user name
- stored user facts
- mentioned topics
- most recent tracked topic

If no memory exists, it tells the user that it does not know much yet.

