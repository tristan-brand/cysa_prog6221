# Part 2 Testing Strategy

The Part 2 test suite is in:

```text
tests/Chatbot.Tests
```

The tests use:

- `Microsoft.NET.Test.Sdk`
- `xunit`
- `xunit.runner.visualstudio`

## Test Areas

### Configuration Tests

File:

```text
tests/Chatbot.Tests/ConfigFileTests.cs
```

Coverage:

- core config files load
- app display configs load and validate
- appsettings files register required config names
- app projects own only display config source files
- keyword response links match shipped response ids
- shipped memory extraction behavior around username contractions

### Tokenizer And Parser Tests

File:

```text
tests/Chatbot.Tests/TokenizerAndParserTests.cs
```

Coverage:

- contractions and simple singular variants
- multi-word alias matching
- longest-match tokenization
- hyphenated phrase normalization
- plural normalization
- single-word keyword and alias matching
- parser response scoring from prompt token links
- multiple phrase aliases in one prompt
- small-talk phrase scoring
- conversation-flow flags
- memory extraction
- affirmative and negative prompts
- memory summary requests

### Response Composer Tests

File:

```text
tests/Chatbot.Tests/ResponseComposerTests.cs
```

Coverage:

- problem disclosures return consent prompts and mark pending action state
- affirmative replies to pending actions return response bodies and clear pending state
- negative replies clear pending state
- help requests can combine primary and secondary responses
- fallback response behavior
- user-name memory acknowledgement
- email-provider memory acknowledgement
- memory summaries with and without known facts

### Conversation Engine Tests

File:

```text
tests/Chatbot.Tests/ConversationEngineTests.cs
```

Coverage:

- user input trimming
- `/exit` session termination
- bot greeting behavior
- bot response preparation after receiving user messages
- session message posting and host disconnection
- invalid turn result handling

## Current Verification Commands

Build the solution:

```bash
dotnet build Chatbot.sln
```

Run tests:

```bash
dotnet test tests/Chatbot.Tests/Chatbot.Tests.csproj
```

Recent verification during documentation/code cleanup passed:

```text
Build succeeded with 0 warnings and 0 errors.
Tests passed: 36/36.
```

## Manual Testing

The beta test report in `Docs/Documentation/CYSA_Beta_Test_Report.md` is still important because it records behavior that automated tests do not fully cover yet.

Manual test focus areas for the next pass:

- composite multi-risk prompts
- help command behavior
- consent flow usefulness
- scam-message vs phishing scoring
- virus/malware routing
- startup greeting behavior across hosts
- empty input behavior in each host

