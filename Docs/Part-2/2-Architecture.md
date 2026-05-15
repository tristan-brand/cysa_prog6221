# Part 2 Architecture

## Architectural Goal

Part 2 separates the chatbot into a reusable core and replaceable presentation hosts. The core should not know whether the user is interacting through a terminal UI, WPF, Avalonia, or a simple console loop.

## High-Level Flow

```text
Host startup
 -> load appsettings/config JSON
 -> validate available config
 -> build PromptTokenizer, PromptParser, ResponseComposer
 -> create Bot, User, Session
 -> run host UI
 -> route user input into the session
 -> publish ConversationUpdate snapshots to output sink
```

## Core Layers

### Configuration

Location:

```text
src/Chatbot.Core/Config
```

Responsibilities:

- load JSON files through `ConfigLoader`
- model JSON files with strongly typed config classes
- validate selected config areas with validators
- provide shared config names through `ConfigNames`

Current validators:

- `ChatbotConfigValidator`
- `DisplayConfigValidator`

Additional validators are still future work.

### Parsing

Location:

```text
src/Chatbot.Core/Conversation/Parsing
```

Responsibilities:

- normalize user prompts
- tokenize configured keywords and aliases
- score response ids from matched keyword links
- score sentiment phrases
- detect conversation-flow flags
- extract memory values with configured regex patterns

Primary classes:

- `PromptTokenizer`
- `PhraseIndex`
- `TextNormalizer`
- `PromptParser`
- `PromptContext`

### Composition

Location:

```text
src/Chatbot.Core/Conversation/Composition
```

Responsibilities:

- select candidate responses from response scores
- choose primary and secondary responses
- apply tone openers and templates
- handle problem-disclosure consent prompts
- handle affirmative/negative consent replies
- compose memory acknowledgements and memory summaries
- update `ChatbotContext`

Primary class:

- `ResponseComposer`

### Conversation Engine

Location:

```text
src/Chatbot.Core/Conversation/Engine
```

Responsibilities:

- represent conversation hosts with `Host`
- represent user messages with `ChatMessage`
- let `User` produce messages from an input adapter
- let `Bot` parse and compose replies
- let `Session` route turns and publish output updates

Important behavior:

- `Session` records message history.
- `Session` publishes `ConversationUpdate` snapshots through `IOutputSink`.
- `Bot` sends the opening greeting once before responding to parsed user input.
- `Bot.ReceiveMessage()` parses input, syncs extracted memory, and prepares the next response.

### Adapters And Contracts

Locations:

```text
src/Chatbot.Core/Adapters
src/Chatbot.Core/Contracts
```

Adapters keep UI-specific input and output out of the core engine:

- `IUserInputSource`
- `IOutputSink`

Contracts describe turn and output results:

- `TurnAction`
- `TurnResult`
- `ConversationUpdate`

## Why This Structure Matters

The current structure makes it possible to improve parsing and response composition without rewriting each UI host. It also makes tests easier because most important behavior lives in `Chatbot.Core` and can be tested without launching a UI framework.

