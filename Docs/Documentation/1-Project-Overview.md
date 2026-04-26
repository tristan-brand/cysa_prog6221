# Project Overview

## What This Project Is

`ST10467724_POE_ChatBot` is a terminal-based cyber safety assistant named `CYSA`. It helps a user learn about:

- password safety
- phishing awareness
- safe browsing
- general help commands
- simple utility actions such as returning the current time

The application is built in C# on .NET 10 and uses a configuration-driven design so chatbot behavior, prompts, messages, and UI text can be changed without rewriting the core conversation engine.

## Main Goal

The project combines:

- conversational logic
- runtime configuration
- validation of external configuration files
- a terminal user interface
- automated tests for important behavior

## Key Features

- Terminal chat interface using `Terminal.Gui`
- Startup screen with ASCII branding and usage tips
- Configurable prompt intents loaded from JSON
- Response selection using pattern matching and intent priorities
- Configurable help and greeting messages
- Clean separation between conversation logic and UI rendering
- Unit tests covering configuration, startup flow, and runtime behavior

## High-Level Runtime Flow

1. `Program` builds the dependency injection container and host.
2. `AppRunner` loads and validates JSON configuration files.
3. `AppRunner` constructs the chatbot, user, session, and terminal UI objects.
4. `TerminalGuiChatApp` starts the event loop.
5. `Session` alternates turns between the user and chatbot.
6. `PromptMatcher` selects a response based on configured intents.
7. `TuiOutputSink` updates the transcript and typing indicator in the UI.

## Technologies Used

- .NET 10
- C#
- `Microsoft.Extensions.Hosting`
- `Microsoft.Extensions.Options`
- `Terminal.Gui`
- `System.Text.Json`
- `xUnit`

## Repository Structure

```text
src/ST10467724_POE_ChatBot
|-- Config
|   |-- Data
|   |-- Loading
|   |-- Models
|   `-- Validation
|-- Contracts
|-- Core
|   |-- ChatMessage
|   |-- Chatbot
|   |-- ChatbotContext
|   |-- Host
|   |-- PromptMatcher
|   |-- Session
|   `-- User
|-- Input
|-- Output
|-- Services
|-- Startup
`-- Ui

tests/ST10467724_POE_ChatBot.Tests
```

## Summary Points

- The project is not just a chatbot script; it is a layered application.
- Core chat behavior is independent from the terminal UI.
- Configuration is treated as part of the system design, not as an afterthought.
- The test suite verifies both configuration quality and conversation behavior.
