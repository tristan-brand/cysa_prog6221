# Design Decisions

## 1. Configuration-Driven Chatbot Behavior

The chatbot does not hardcode most prompts and responses in the domain classes. Instead, prompt intents and chatbot text live in JSON files.

### Why this was chosen

- easier to update behavior without recompiling code
- cleaner separation between logic and content
- simpler maintenance and content updates

### Trade-off

- configuration must be validated carefully before runtime

That trade-off is handled by the validator classes in `Config/Validation`.

## 2. Dedicated Validation Layer

The project validates prompt, chatbot, and display configuration before the chat session starts.

### Why this was chosen

- catches invalid JSON structure or missing values early
- avoids confusing runtime crashes later in the session
- supports safer use of external configuration files

### Example

- invalid regex patterns in prompt intents are rejected before the app runs
- invalid theme colors are rejected before the UI is rendered

## 3. Session-Oriented Conversation Engine

The `Session` class controls turn-taking between two `Host` instances.

### Why this was chosen

- centralizes the conversation loop in one place
- makes the bot and user participants easier to reason about
- avoids scattering message routing logic across the UI

### Benefit

The bot and user are treated as participants in the same conversation model, which keeps the design object-oriented and consistent.

## 4. Host Abstraction

Both `User` and `Chatbot` inherit from `Host`.

### Why this was chosen

- creates a shared contract for participants
- supports polymorphism in the session loop
- makes future participant types possible

### Result

Inheritance is used for a clear domain concept rather than only for code reuse.

## 5. Interface-Based Services for Time and Randomness

The project uses:

- `IClock`
- `IRandomProvider`
- `IConfigLoader`
- `IConfigValidator<T>`
- `IUserInputSource`
- `IOutputSink`

### Why this was chosen

- improves testability
- reduces coupling
- makes behavior deterministic in unit tests

### Example

`PromptMatcher` can be tested without relying on the real system clock or random number generator.

## 6. Presentation Mapping With a Presenter

`ChatTranscriptPresenter` converts `ChatMessage` objects into `ChatMessageViewModel` records.

### Why this was chosen

- keeps rendering concerns out of the domain model
- makes the UI simpler
- creates a cleaner boundary between session data and presentation logic

## 7. Terminal GUI Instead of Plain Console Output

The project uses `Terminal.Gui` rather than only `Console.WriteLine`.

### Why this was chosen

- provides a clearer distinction between user and bot messages
- allows a startup screen, typing indicator, and message cards

### Result

This creates a clearer and more structured terminal experience.

## 8. Focus on Extensibility

There are placeholders or extension points for:

- GUI input
- GUI output
- voice input
- text-to-speech output

### Why this matters

Even where those are not fully implemented, they establish clear extension points and a scalable foundation.

## Good Design Talking Points

- The design favors readability and maintainability over cleverness.
- Core chat behavior is isolated from the UI framework.
- Errors are handled early and explicitly.
- The codebase is small enough to understand, but structured enough to scale.
