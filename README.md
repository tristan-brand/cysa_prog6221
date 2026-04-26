# ST10467724 POE ChatBot

[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/RnhAINVW)

`CYSA` is a console-based cybersecurity awareness chatbot built in C# and .NET.
The application is designed around configuration-driven behavior, with prompt matching,
theme settings, and chatbot text loaded from JSON files at runtime rather than hardcoded
into the main application flow.

The current implementation uses a terminal UI (`Terminal.Gui`) for the console experience.
It presents a startup screen, a scrolling chat transcript, a fixed input area, sender-aware
message cards, and configurable UI text and theme accents.

## Submission
- Youtube link demo : https://youtu.be/D_oLYb2rieI
- Github CI Commit Success Screenshot:
![alt text](github_ci_ss.png)
- Part 1 Submission Commit tag:
  - The final commit for part 1 marking will have a tag: `part1-submission`
  - For marking, `git checkout part1-submission` will retrieve that repo state

## Features

- Configuration-driven chatbot identity, messages, prompt rules, and display theme
- Prompt intent matching using regex-based patterns
- Config-driven help intent that returns the chatbot's configured help items
- Personalized startup flow that lets the user enter a name before chat begins
- One-time startup greeting audio when the startup screen loads
- Chatbot conversation context for greeting and future memory-oriented behavior
- Session-based conversation flow between user and bot
- Terminal chat UI with:
  - startup screen with ASCII art, usage tips, name entry, and greeting audio
  - fixed bottom input area
  - scrollable transcript
  - sender-aware message styling
  - temporary typing indicator before bot responses
- Validation for shipped configuration files
- Automated build and test coverage with xUnit

## Project Structure

- `src/ST10467724_POE_ChatBot/Program.cs`
  - application entry point and host startup
- `src/ST10467724_POE_ChatBot/Startup/`
  - runtime composition and startup flow
- `src/ST10467724_POE_ChatBot/Core/`
  - chatbot logic, session flow, messages, hosts, and prompt matching
- `src/ST10467724_POE_ChatBot/Config/`
  - configuration models, loaders, and validators
- `src/ST10467724_POE_ChatBot/Ui/`
  - terminal UI host and chat window
- `src/ST10467724_POE_ChatBot/Input/`
  - input source abstractions and TUI input adapter
- `src/ST10467724_POE_ChatBot/Output/`
  - output sink abstractions and TUI/TTS output adapters
- `tests/ST10467724_POE_ChatBot.Tests/`
  - xUnit test suite for config validation, core behavior, and runtime-style conversation flow

## Configuration Files

The application loads configuration from JSON files in:

- `src/ST10467724_POE_ChatBot/Config/Data/PromptConfig.json`
- `src/ST10467724_POE_ChatBot/Config/Data/ChatbotConfig.json`
- `src/ST10467724_POE_ChatBot/Config/Data/DisplayConfig.json`

These files control:

- prompt patterns and chatbot responses
- chatbot identity, UI text, startup screen content, and help content
- display sizing constraints and theme colors

## Running The Application

From the repository root:

```bash
dotnet run --project src/ST10467724_POE_ChatBot/ST10467724_POE_ChatBot.csproj
```

## Running Tests

Build the test project:

```bash
dotnet build tests/ST10467724_POE_ChatBot.Tests/ST10467724_POE_ChatBot.Tests.csproj
```

Run the tests:

```bash
dotnet test tests/ST10467724_POE_ChatBot.Tests/ST10467724_POE_ChatBot.Tests.csproj
```

## Development Notes

- Primary development was done in `VS Code` using `WSL`.
- The main build, run, and test workflow was executed in that environment.
- A test run in `Visual Studio` was also completed successfully.
- That `Visual Studio` check was not used as the primary runtime target and was not as thorough as the `VS Code` + `WSL` workflow.

## Continuous Integration

GitHub Actions runs on every push and pull request.

The workflow:

- restores NuGet packages
- verifies formatting with `dotnet format --verify-no-changes`
- builds the solution in `Release`
- runs the xUnit test suite

## Current Design Notes

- `Session` owns the authoritative conversation history
- `Session` publishes `ConversationUpdate` snapshots to output sinks after each message
- `ChatWindow` is responsible for terminal rendering, startup input, and chat input only
- `Chatbot` owns bot-specific conversational context through `ChatbotContext`
- startup-screen name capture is applied before the conversation begins so the opening greeting can be personalized
- startup greeting audio is triggered once during startup-screen initialization
- display colors remain platform-neutral in config and are mapped to terminal colors inside the TUI layer

## Ownership Model

The project uses a simple ownership model to keep orchestration responsibilities clear:

- `Program`: the boot layer; responsible for process startup, host construction, startup handoff, and top-level exception handling
- `AppRunner`: the composition layer; responsible for loading configuration, validating configuration, constructing the runtime object graph, and selecting the application surface
- `Session`: the conversation layer; responsible for conversation orchestration, turn-taking, message routing, transcript history, and session termination
- `TerminalGuiChatApp`: the terminal host layer; responsible for terminal UI lifetime and `Terminal.Gui` event-loop orchestration while the session runs
- `ChatWindow`: the terminal presentation layer; responsible for transcript rendering, terminal-specific visuals, and user input capture

In short:

- conversation orchestration = `Session`
- UI/event-loop orchestration = `TerminalGuiChatApp`
- composition orchestration = `AppRunner`

## Limitations
The following limitations or exclusions are present in the current build. These inteded features will be added a later stage for future submissions.
- Audio playback in TUI output implemented but funtional. Testing and debugging required.
- Functional text-to-speech I/O adapters 
- A testing / demo feature script for marking purposes
- WPF I/O adapters
- Refinement and optimization
- Richer prompt intent detection and responses
- Richer interaction capabilities with the bot

## AI Usage Declaration

AI assistance was used during development for the following:

- Code refinement
- Documentation support
- README updates
- Generation HTML class-maps
- Test suite generation
- Testing

