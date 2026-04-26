# Testing Strategy

## Overview

The test project validates both correctness and maintainability. It does not only test one path through the chatbot. It covers:

- configuration loading
- configuration validation
- startup orchestration
- core runtime behavior
- output behavior for text-to-speech

## Test Categories

### Configuration Loading

`ConfigLoaderTests`

- verifies relative path loading
- verifies absolute path loading
- verifies missing path handling
- verifies invalid JSON handling

### Configuration Validation

`PromptConfigValidatorTests`

- fallback intent must exist
- duplicate intent names are rejected
- invalid regex patterns are rejected
- unsupported actions are rejected

`ChatbotConfigValidatorTests`

- required bot fields must exist
- help items and farewell items are checked

`DisplayConfigValidatorTests`

- dimensions must be positive
- defaults cannot be smaller than minimum sizes
- theme colors must be valid hex values

### Startup and Integration-Oriented Behavior

`AppRunnerTests`

- verifies startup fails correctly when required config paths are missing

`ShippedConfigurationTests`

- verifies the actual repository configuration files still load and validate

### Core Behavior

`CoreBehaviorTests`

- user exit command handling
- user message trimming
- chatbot greeting behavior
- chatbot response preparation
- help response behavior
- session history and disconnection behavior

### Output Behavior

`TTSOutputSourceTests`

- latest message text is passed to the TTS sink
- invalid input and cancellation are handled correctly

## Why the Test Design Matters

- It proves the project is more than a UI demonstration.
- It supports refactoring with less risk.
- It reflects good engineering practice.
- It validates both happy paths and error paths.

## Summary

The test suite protects both the architecture and the user-facing features. It covers configuration safety, runtime behavior, and core conversation flow, which makes the application more reliable and easier to evolve.
