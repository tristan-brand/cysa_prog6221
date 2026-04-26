# Demo Guide

## Objective

The application demonstrates:

- configuration-driven
- architecturally clean
- user-friendly in the terminal
- supported by automated tests

## Setup

Run:

```bash
dotnet build ST10467724_POE_ChatBot.sln
dotnet test tests/ST10467724_POE_ChatBot.Tests/ST10467724_POE_ChatBot.Tests.csproj
dotnet run --project src/ST10467724_POE_ChatBot/ST10467724_POE_ChatBot.csproj
```

## Demo Flow

### 1. Introduce the Project

`CYSA` is a terminal-based cyber safety chatbot. It uses JSON configuration, validation, a layered architecture, and automated tests to provide a maintainable chatbot application.

### 2. Repository Structure

Main folders:

- `Config`
- `Core`
- `Input`
- `Output`
- `Startup`
- `Ui`
- `tests`

The folders mirror the architecture. Configuration, domain logic, UI, and testing are separated rather than mixed together.

### 3. Startup

Relevant files:

- `Program.cs`
- `Startup/AppRunner.cs`

`Program` builds the host and registers services. `AppRunner` loads config, validates it, creates the runtime objects, and starts the terminal application.

### 4. Conversation Engine

Relevant files:

- `Core/Session.cs`
- `Core/Host.cs`
- `Core/Chatbot.cs`
- `Core/User.cs`

`Session` controls the turn-based conversation. The user and chatbot are both modeled as hosts, so the session can alternate turns cleanly.

### 5. Prompt Matching

Relevant files:

- `Core/PromptMatcher.cs`
- `Config/Data/PromptConfig.json`

The bot behavior is mostly driven by prompt intents in JSON. The matcher processes those intents by priority and either returns a configured response or performs an action like help or current time.

### 6. User Interface

Relevant files:

- `Ui/TerminalGuiChatApp.cs`
- `Ui/Views/ChatWindow.cs`
- `Output/TuiOutputSink.cs`

The terminal UI is separated from the domain logic. The output sink pushes updates into the window, and the presenter converts domain messages into view models for rendering.

### 7. Run the Application

Example prompts:

- `hello`
- `help`
- `what time is it?`
- `what is phishing`
- `how to create a strong password`
- `safe browsing tips`
- an unknown phrase to trigger fallback
- `/exit`

### 8. Tests

Command:

```bash
dotnet test tests/ST10467724_POE_ChatBot.Tests/ST10467724_POE_ChatBot.Tests.csproj
```

The test suite covers config loading, validators, startup behavior, and conversation flow. That helps prove the application works beyond the visible UI behavior.

## Summary Script

### Opening

> My project is CYSA, a cyber safety assistant built in C# on .NET 10. I designed it as a layered, configuration-driven chatbot rather than a single-file script.

### Architecture

> The architecture starts with `Program`, which sets up dependency injection. `AppRunner` then loads and validates configuration, constructs the chatbot session, and starts the terminal UI. The `Session` class coordinates turn-taking between the user and chatbot, while `PromptMatcher` handles response logic from configured intents.

### UI

> The terminal interface is built with `Terminal.Gui`. I separated rendering from domain behavior so the chatbot engine remains testable and maintainable.

### Closing

> The main strength of this project is that it combines clean architecture, configuration management, user interaction, and automated testing in one cohesive chatbot application.

## Common Questions

- Why did you use JSON config instead of hardcoding responses?
- Why did you separate `Session` from `ChatWindow`?
- How does the app prevent invalid configuration from crashing at runtime?
- How could this architecture support a future voice or GUI interface?
- What does the test suite cover?

## Answers

- JSON config improves maintainability and separates content from code.
- `Session` owns conversation flow, while `ChatWindow` owns rendering only.
- Validators catch invalid configuration before the app starts.
- Input and output are abstracted through interfaces, so new frontends can be added with less change to core logic.
- Tests verify both business logic and startup/configuration behavior.
