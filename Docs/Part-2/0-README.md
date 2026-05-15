# CYSA Part 2 Documentation

This folder documents the Part 2 implementation of `CYSA`, the cybersecurity awareness chatbot.

Part 1 described a smaller console-oriented build. Part 2 expands the project into a multi-host .NET solution with a shared core runtime, richer configuration, smarter prompt tokenization, response scoring, sentiment-aware composition, memory handling, and automated tests.

## Contents

- [Project Overview](./1-Project-Overview.md)
- [Architecture](./2-Architecture.md)
- [Host Applications](./3-Host-Applications.md)
- [Configuration And Response Mapping](./4-Configuration-And-Response-Mapping.md)
- [Smart Tokenizer And Prompt Parsing](./5-Smart-Tokenizer-And-Prompt-Parsing.md)
- [Response Composition And Memory](./6-Response-Composition-And-Memory.md)
- [Testing Strategy](./7-Testing-Strategy.md)
- [Known Issues And Future Work](./8-Known-Issues-And-Future-Work.md)

## Current Build Summary

The current solution targets .NET 10 and is organized around `Chatbot.Core`, with host applications for TUI, WPF, Avalonia, and a minimal console runner.

The primary shipping response pipeline is:

```text
User input
 -> PromptTokenizer
 -> PromptParser
 -> PromptContext
 -> ResponseComposer
 -> ChatbotContext updates
 -> Session output update
 -> Active host UI
```

The in-progress `Conversation/Response` refactor exists in source control, but is excluded from the current `Chatbot.Core` build. The active implementation is `Conversation/Composition/ResponseComposer.cs`.

