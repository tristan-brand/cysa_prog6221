# Known Issues And Future Work

The beta test report identified several issues. One major issue, name memory, has been addressed in the current implementation. The remaining issues are documented here as known limitations rather than hidden defects.

## Addressed Since Beta Test

### Name Memory

Beta finding:

```text
"my name is X" was not acknowledged.
```

Current status:

- extracted `UserName` memory is acknowledged by `ResponseComposer`
- `ChatbotContext.UpdateUserName()` stores the name
- memory summary can include the stored name

Remaining related work:

- improve combined greeting/name inputs such as `Hi CYSA, im Willie`
- safely expand name regexes without confusing names and sentiments

## Known Issues Carried Forward

### Help Command

`help` does not yet return the configured `helpHeader` and `helpItems` from `ResponseConfig.SystemMessages`.

Planned direction:

- add explicit command or help-routing behavior
- avoid treating standalone `help` as consent

### Composite Responses

Composite multi-topic responses can be unreliable.

Observed behavior:

- high-risk multi-disclosure prompts sometimes return only one topic
- some simple single-topic prompts return too many related subtopics

Planned direction:

- tune `secondaryWithinTopScore`
- consider including all candidates above a minimum score
- consider special handling for high-risk extracted memory flags

### Immediate Steps

The consent flow currently repeats the normal response body after the user says yes.

Planned direction:

- add separate action-step content such as `immediateSteps`
- keep overview content and urgent action content distinct

### Virus/Malware Mapping

Inputs such as `I think I have a virus` can route to the attachments topic instead of antivirus/malware.

Planned direction:

- inspect keyword scores for virus-related prompts
- adjust keyword links, weights, or priorities

### Scam Message Mapping

`scam message` inputs can lose to broader phishing email/link responses.

Planned direction:

- reduce or remove broad `scam -> phishing_email_link` weighting
- improve `scam_messages` priority or scoring
- test tie-breaking behavior explicitly

### Startup Greeting And ASCII Art

Startup behavior differs between hosts. Some config-backed startup text is not consistently shown in every host.

Planned direction:

- clarify which hosts should show startup screens
- keep console development behavior minimal but documented
- ensure TUI startup behavior matches config expectations

### Help Request Plus Disclosure

When the user discloses a problem and asks what to do in the same prompt, the bot can still ask whether they want steps.

Planned direction:

- make explicit help requests bypass the consent offer
- go directly to action-step guidance when user intent is clear

### Calm Tone Threshold

Calm tone can fail when only one calm phrase matches because sentiment weight may be below the configured threshold.

Planned direction:

- tune `SentimentConfig`
- tune phrase weights
- add tests for single-phrase tone activation

### Input Edge Cases

Short or empty input needs more manual testing across hosts.

Planned direction:

- ensure blank input does not crash or create noisy turns
- consider friendly hints for one-character input

## In-Progress Refactor

The folder below is intentionally excluded from the current build:

```text
src/Chatbot.Core/Conversation/Response
```

It contains early work toward a cleaner response model:

- `Response`
- `Composer`
- `Configuration`
- `Tone`
- `Tones`

This refactor should not be treated as shipping behavior until it replaces or integrates with the current `Conversation/Composition/ResponseComposer.cs` pipeline.

