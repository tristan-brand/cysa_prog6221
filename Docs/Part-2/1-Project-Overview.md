# Part 2 Project Overview

## Purpose

`CYSA` is a cybersecurity awareness chatbot. It helps users reason about common cyber safety topics such as passwords, phishing, public Wi-Fi, suspicious links, scam messages, malware, banking safety, MFA, and account recovery.

The Part 2 build moves the project from a single console-style implementation toward a layered chatbot platform:

- one shared core runtime
- multiple UI hosts
- configuration-driven response content
- weighted response mapping
- smart tokenization for aliases and multi-word phrases
- sentiment-aware tone templates
- conversation memory
- automated tests for core behavior

## What Changed Since Part 1

Part 1 focused on a terminal/chatbot experience with configuration and a clear ownership split. Part 2 keeps that direction but expands it substantially.

Major changes:

- The project was split into multiple `.csproj` projects under `src/`.
- `Chatbot.Core` now owns the shared runtime, parser, composer, config models, validators, services, contracts, and conversation engine.
- UI-specific code moved into separate host projects:
  - `Chatbot.Tui`
  - `Chatbot.Wpf`
  - `Chatbot.Avalonia`
  - `Chatbot.Console`
- Prompt matching now uses `PromptTokenizer`, `PhraseIndex`, `PromptToken`, and `TokenKind`.
- Keyword configuration now maps terms and aliases to weighted response ids.
- `ResponseComposer` now handles response selection, composite responses, tone templates, consent flow, fallback, memory acknowledgement, and memory summaries.
- Conversation state is now carried through `ChatbotContext`.
- Test coverage was expanded to cover configuration files, parser/tokenizer behavior, response composition, and engine/session behavior.

## Current Projects

|Project|Purpose|
|-|-|
|`src/Chatbot.Core`|Shared chatbot runtime and configuration logic.|
|`src/Chatbot.Tui`|Terminal UI host using `Terminal.Gui`.|
|`src/Chatbot.Wpf`|WPF desktop host using the shared core runtime.|
|`src/Chatbot.Avalonia`|Avalonia development/testing desktop host.|
|`src/Chatbot.Console`|Minimal development/testing console host.|
|`tests/Chatbot.Tests`|xUnit test suite for the current runtime.|

## Current Release Boundary

The current release build uses:

- `Conversation/Parsing`
- `Conversation/Composition/ResponseComposer.cs`
- `Conversation/Engine`
- `Conversation/Context`
- configuration files under `Config/Data`

The following namespace is intentionally not part of the current compiled release:

```text
src/Chatbot.Core/Conversation/Response
```

That folder contains an in-progress response refactor for a later publish. It is excluded in `Chatbot.Core.csproj` with:

```xml
<Compile Remove="Conversation/Response/**/*.cs" />
```

