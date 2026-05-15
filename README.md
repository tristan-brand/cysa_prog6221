# ST10467724 POE ChatBot

`CYSA` is a cybersecurity awareness chatbot built in C# and .NET 10. The solution is split into a shared chatbot core plus multiple host applications that exercise the same conversation runtime through different presentation layers.

The shipped runtime is configuration-driven: chatbot identity, prompt matching, response content, sentiment handling, tone templates, conversation-flow rules, and UI text are loaded from JSON instead of being hardcoded into the host applications.

## Submission Details
### Part 1
- Part 1 Submission Commit tag:
  - The final commit for part 1 marking will have a tag: part1-submission
  - For marking, run the following for applicable repo state
```sh
git checkout part1-submission
```
- YouTube Demo Video: https://youtu.be/D_oLYb2rieI
### Part 2
- Part 2 Submission Commit tag:
  - The final commit for part 2 marking will have a tag: part2-submission
  - For marking, run the following for applicable repo state
```sh
git checkout part2-submission
```
- YouTube Demo Video: https://youtu.be/TB69jdW3Ljw

## Current Implementation

The primary application flow is:

1. A host application loads `appsettings.json` and the JSON configuration files.
2. Configuration models are validated where validators are available.
3. `PromptTokenizer` and `PromptParser` turn user input into response scores, sentiment scores, conversation-flow flags, and extracted memory.
4. `ResponseComposer` selects the best response definition, applies tone templates, handles consent-based action prompts, and updates `ChatbotContext`.
5. `Session` coordinates turn-taking between a `User` host and a `Bot` host.
6. The selected UI adapter renders `ConversationUpdate` snapshots and captures user input.

The current release path uses the existing `Conversation/Composition/ResponseComposer.cs` pipeline. The newer `Conversation/Response` refactor is present in the repository but excluded from the current `Chatbot.Core` build until it is ready for a later publish.

## Features

- Configuration-driven chatbot identity, responses, keywords, sentiment phrases, tone templates, and conversation-flow rules
- Weighted keyword and alias matching through `KeywordConfig.json`
- Sentiment-aware response openers and templates through `ToneConfig.json`
- Composite responses when multiple high-confidence topics are detected
- Follow-up and consent flow for action-step responses
- Lightweight conversation memory for names, user facts, mentioned topics, pending actions, and recent response context
- Memory summary support when the user asks what the chatbot remembers
- Shared conversation engine with host, session, message, input, and output abstractions
- Terminal UI using `Terminal.Gui`
- WPF desktop host
- Avalonia desktop host for development/testing
- Console host for development/testing and quick parser/composer checks
- xUnit test coverage for configuration, parsing/tokenization, response composition, and conversation engine behavior

## Solution Structure

- `Chatbot.sln`
  - Visual Studio solution containing all source and test projects.
- `src/Chatbot.Core/`
  - Shared chatbot runtime, configuration loading, validators, parser/tokenizer, response composer, conversation context, session engine, contracts, services, and graph utilities.
- `src/Chatbot.Tui/`
  - Terminal UI host built with `Terminal.Gui`. This is the richest console-style host and includes startup flow, transcript rendering, fixed input, and output/input adapters.
- `src/Chatbot.Wpf/`
  - WPF desktop host that uses the shared core runtime through WPF input/output adapters and MVVM view models.
- `src/Chatbot.Avalonia/`
  - Avalonia desktop host for development/testing. It exercises the shared runtime in a cross-platform UI prototype.
- `src/Chatbot.Console/`
  - Minimal console host for development/testing. It is useful for fast runtime checks without a full UI.
- `tests/Chatbot.Tests/`
  - xUnit test suite covering config files, parser/tokenizer behavior, response composition, and session/engine flow.

## Core Runtime Layout

- `Adapters/`
  - `IUserInputSource` and `IOutputSink` abstractions used by UI hosts.
- `Config/Loading/`
  - JSON configuration loader.
- `Config/Models/`
  - Strongly typed models for all configuration files.
- `Config/Validation/`
  - Validators for chatbot and display configuration.
- `Conversation/Composition/`
  - Current response composition pipeline used by the shipping build.
- `Conversation/Context/`
  - Prompt-level and chatbot-level state objects.
- `Conversation/Engine/`
  - `Session`, `Host`, `User`, `Bot`, and `ChatMessage` orchestration.
- `Conversation/Parsing/`
  - Prompt parsing, sentiment detection, flow detection, memory extraction, and tokenization.
- `Conversation/Response/`
  - In-progress response refactor excluded from the current release build.
- `Contracts/`
  - `TurnAction`, `TurnResult`, and `ConversationUpdate` contracts passed between engine and output layers.
- `Services/`
  - Time and randomness abstractions.
- `Structs/`
  - Graph helper types used to represent keyword-to-response relationships.

## Configuration Files

Core configuration is stored in:

- `src/Chatbot.Core/Config/Data/ChatbotConfig.json`
- `src/Chatbot.Core/Config/Data/KeywordConfig.json`
- `src/Chatbot.Core/Config/Data/ResponseConfig.json`
- `src/Chatbot.Core/Config/Data/SentimentConfig.json`
- `src/Chatbot.Core/Config/Data/ToneConfig.json`
- `src/Chatbot.Core/Config/Data/ConversationFlowConfig.json`

Host-specific configuration is stored alongside each host where needed:

- `src/Chatbot.Tui/appsettings.json`
- `src/Chatbot.Tui/Config/Data/DisplayConfig.json`
- `src/Chatbot.Wpf/appsettings.json`
- `src/Chatbot.Wpf/Config/Data/DisplayConfig.json`
- `src/Chatbot.Avalonia/appsettings.json`
- `src/Chatbot.Avalonia/Config/Data/DisplayConfig.json`

The configuration files control:

- chatbot name, startup text, UI labels, and default messaging
- keyword phrases, aliases, weighted response links, and matching roles
- response headers, body lines, priority, memory keys, and optional action prompts
- sentiment phrases and minimum scoring thresholds
- tone-specific openers and templates
- conversation-flow phrases for help requests, follow-ups, affirmative/negative responses, memory summaries, and regex-based memory extraction
- host display themes and colors

## Running

Run the primary terminal UI:

```bash
dotnet run --project src/Chatbot.Tui/Chatbot.Tui.csproj
```

Run the WPF host:

```bash
dotnet run --project src/Chatbot.Wpf/Chatbot.Wpf.csproj
```

Run the Avalonia development/testing host:

```bash
dotnet run --project src/Chatbot.Avalonia/Chatbot.Avalonia.csproj
```

Run the minimal console development/testing host:

```bash
dotnet run --project src/Chatbot.Console/Chatbot.Console.csproj
```

## Building And Testing

Build the full solution:

```bash
dotnet build Chatbot.sln
```

Run the test suite:

```bash
dotnet test tests/Chatbot.Tests/Chatbot.Tests.csproj
```

The current test suite uses:

- `Microsoft.NET.Test.Sdk`
- `xunit`
- `xunit.runner.visualstudio`

## Package References

- `Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`, `Avalonia.Fonts.Inter`, and `AvaloniaUI.DiagnosticsSupport`
  - Used by the Avalonia development/testing desktop host.
  - Reference: [Avalonia Getting Started](https://docs.avaloniaui.net/docs/get-started/) and [Avalonia documentation](https://docs.avaloniaui.net/).
- `CommunityToolkit.Mvvm`
  - Used by Avalonia view models.
  - Reference: [Introduction to the MVVM Toolkit](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/).
- `Microsoft.Extensions.Hosting`
  - Used by the TUI startup host infrastructure.
  - Reference: [.NET Generic Host](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host).
- `Terminal.Gui`
  - Used by the terminal UI host.
  - Reference: [Terminal.Gui documentation](https://gui-cs.github.io/Terminal.Gui/) and [Terminal.Gui GitHub repository](https://github.com/gui-cs/Terminal.Gui).
- WPF framework support
  - Enabled through the `Microsoft.NET.Sdk` project with `UseWPF`.
  - Reference: [Windows Presentation Foundation documentation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/).
- `Microsoft.NET.Test.Sdk`
  - Used by `dotnet test` to discover and run the test project.
  - Reference: [`dotnet test` command](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-test) and [Microsoft.NET.Test.Sdk on NuGet](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/).
- `xunit`
  - Used as the unit testing framework.
  - Reference: [xUnit.net getting started](https://xunit.net/docs/getting-started/v3/getting-started).
- `xunit.runner.visualstudio`
  - Used to integrate xUnit tests with Visual Studio and `dotnet test` discovery.
  - Reference: [xunit.runner.visualstudio on NuGet](https://www.nuget.org/packages/xunit.runner.visualstudio/).

## Development Notes

- The solution targets .NET 10.
- `Chatbot.Core` is the shared runtime and should remain UI-independent.
- UI hosts communicate with the runtime through input/output adapters and presentation mappers.
- `Chatbot.Console` and `Chatbot.Avalonia` are explicitly development/testing environments.
- `Conversation/Response/**/*.cs` is excluded from the current `Chatbot.Core` build because it is an in-progress refactor for a future publish.
- The current release build should rely on `Conversation/Composition/ResponseComposer.cs`.

## Ownership Model

- `AppRunner`
  - Loads configuration, validates available configuration models, constructs parser/composer/session objects, and wires the host UI.
- `Session`
  - Owns conversation turn-taking, message routing, transcript history, and session termination.
- `Bot`
  - Parses incoming user messages and produces chatbot messages through `ResponseComposer`.
- `User`
  - Reads input through the active `IUserInputSource`.
- `IOutputSink`
  - Publishes conversation updates to the active host UI.
- `ChatTranscriptPresenter`
  - Converts engine messages into UI-specific presentation models.
- `ChatWindow`
  - Owns terminal rendering and input capture for the TUI host.

## Limitations And In-Progress Work

- The `Conversation/Response` namespace is a planned response refactor and is not part of the current release build.
- Additional validators are still needed for every config file beyond the current chatbot/display validators.
- Console and Avalonia hosts are development/testing environments rather than final production targets.
- Prompt matching is configuration-driven and practical, but still rule-based rather than ML/NLP-based.
- Further UI polish, accessibility refinement, and release packaging are future work.

## Known Issues

- `help` does not yet return the configured help content from `systemMessages`.
- Composite multi-topic responses are still unreliable for high-risk inputs that mention several issues at once.
- The "yes" / immediate-steps flow currently repeats the same response body instead of using separate, more concrete action-step content.
- Some response mapping still needs tuning, especially `virus` inputs routing to the attachments topic instead of antivirus/malware.
- `scam message` inputs can lose to the broader phishing email/link topic because keyword weights and priority tie-breaking still need adjustment.
- If a user both discloses a problem and explicitly asks what to do, the bot may still ask for consent instead of going directly to action steps.
- Calm tone detection needs tuning because single calm phrases may not meet the current sentiment threshold.
- Greeting and name capture in one sentence, such as `Hi CYSA, im [Name]`, still needs safer parsing.
- Single-topic queries can sometimes return too many related subtopics, while more dangerous multi-topic queries can return too few.

## AI Usage Declaration

AI assistance was used during development for the following:

- Code refinement
- Documentation support
- README updates
- Generation HTML class-maps
- Test suite generation
- Testing
