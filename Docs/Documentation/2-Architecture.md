# Architecture

## Architectural Style

The project uses a layered, composition-based architecture. Each layer has a specific responsibility:

- boot layer for application startup
- composition layer for wiring dependencies
- configuration layer for loading and validating external settings
- domain layer for chat behavior and session flow
- input/output abstraction layer for extensibility
- presentation layer for terminal rendering

This keeps the chatbot logic separate from framework-specific concerns like dependency injection and terminal rendering.

## Layer Overview

```mermaid
flowchart TD
    A[Program] --> B[AppRunner]
    B --> C[ConfigLoader]
    B --> D[Validators]
    B --> E[PromptMatcher]
    B --> F[ChatWindow]
    B --> G[TuiInputSource]
    B --> H[TuiOutputSink]
    B --> I[Session]
    I --> J[Chatbot]
    I --> K[User]
    H --> F
    G --> F
    E --> J
```

## Main Components

### 1. Boot Layer

`Program.cs`

- creates the .NET host
- registers services in dependency injection
- binds path options from configuration
- resolves `AppRunner`
- handles top-level exceptions

### 2. Composition Layer

`Startup/AppRunner.cs`

- requests config paths
- loads JSON config files
- validates them
- creates the runtime object graph
- starts the terminal application

This class is the central composition point of the app.

### 3. Configuration Layer

`Config/Loading`

- `ConfigLoader` resolves file paths and deserializes JSON

`Config/Models`

- strongly typed models for chatbot, display, prompts, and paths

`Config/Validation`

- validates the loaded configuration before startup continues

This design prevents bad config from causing hidden runtime failures later.

### 4. Domain Layer

`Core`

- `Host` is the abstract base type for participants
- `User` reads user input and creates chat turns
- `Chatbot` receives user messages and prepares responses
- `PromptMatcher` matches user prompts to configured intents
- `Session` coordinates turn-taking, history, and routing
- `ChatMessage` and `ChatbotContext` store conversation state

This is the heart of the application.

### 5. Input and Output Abstractions

`Input`

- `IUserInputSource` defines how user text is captured
- `TuiInputSource` reads from the terminal window

`Output`

- `IOutputSink` defines how session updates are presented
- `TuiOutputSink` renders updates in the terminal UI
- `TtsOutputSink` shows a future-friendly extension path for voice output

These abstractions make the core session logic less dependent on a single UI implementation.

### 6. Presentation Layer

`Ui`

- `TerminalGuiChatApp` owns the `Terminal.Gui` lifecycle
- `ChatWindow` renders the startup screen, transcript, and input box
- `ChatTranscriptPresenter` converts domain messages into view models

This layer transforms chat state into a usable visual interface.

## Runtime Sequence

```mermaid
sequenceDiagram
    participant P as Program
    participant A as AppRunner
    participant L as ConfigLoader
    participant V as Validators
    participant T as TerminalGuiChatApp
    participant S as Session
    participant U as User
    participant B as Chatbot
    participant M as PromptMatcher
    participant O as TuiOutputSink

    P->>A: RunAsync()
    A->>L: LoadConfig(...)
    A->>V: Validate(config)
    A->>T: Create and start app
    T->>S: RunAsync()
    S->>O: InitializeAsync()
    S->>B: ProduceTurnAsync()
    B-->>S: Greeting
    S->>O: PostConversationUpdateAsync()
    S->>U: ProduceTurnAsync()
    U-->>S: User message
    S->>B: ReceiveMessage(...)
    B->>M: MatchResponse(...)
    M-->>B: Response text
    S->>B: ProduceTurnAsync()
    B-->>S: Bot reply
    S->>O: PostConversationUpdateAsync()
```

## Architectural Strengths

- It improves maintainability by separating configuration, domain logic, and UI logic.
- It supports testing because important services use interfaces and injected dependencies.
- It creates a path for future extension, such as voice input or alternate output sinks.

## Key Strengths

- strong separation of concerns
- configuration-driven behavior
- testability through abstractions
- clear startup pipeline
- reusable session engine independent of the terminal view
