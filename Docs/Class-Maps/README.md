# Class Maps

This folder contains the layered HTML class maps for the `ST10467724_POE_ChatBot` project.

## Purpose

These files provide a visual overview of the project structure and runtime relationships between major classes.
They are intended to support documentation, revision, and presentation by showing the architecture in a more visual format than the Markdown documents alone.

## Usage

Open the HTML files in a web browser.
Each page focuses on a different layer of the application so the architecture can be reviewed gradually instead of all at once.

Recommended viewing order:

1. [Layer 1 - Overview](./ClassMap-Layer-1-Overview.html)
2. [Layer 2 - Startup And Config](./ClassMap-Layer-2-Startup-Config.html)
3. [Layer 3 - Core Conversation](./ClassMap-Layer-3-Core-Conversation.html)
4. [Layer 4 - UI And Adapters](./ClassMap-Layer-4-UI-Adapters.html)

## File Notes

- `ClassMap-Layer-1-Overview.html`
  Overall runtime view of the application.
- `ClassMap-Layer-2-Startup-Config.html`
  Startup, dependency composition, configuration loading, and validation flow.
- `ClassMap-Layer-3-Core-Conversation.html`
  Core chatbot conversation model, session flow, and prompt matching.
- `ClassMap-Layer-4-UI-Adapters.html`
  Terminal UI, presentation classes, output sinks, input sources, and extension points.
- `classmap.css`
  Shared stylesheet used by the class map pages.

## Notes

- The class maps are architectural summaries, not full UML diagrams.
- They focus on the most important relationships in the current implementation.
- When the project structure changes, these files should be updated alongside the documentation in `Docs/Documentation`.
