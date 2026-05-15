#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROMPTS_FILE="$ROOT_DIR/console-stress-test-prompts.txt"
PROJECT="$ROOT_DIR/src/Chatbot.Console/Chatbot.Console.csproj"

if [[ ! -f "$PROMPTS_FILE" ]]; then
  printf 'Prompt file not found: %s\n' "$PROMPTS_FILE" >&2
  exit 1
fi

printf 'Running Chatbot.Console stress prompts\n'
printf 'Project: %s\n' "$PROJECT"
printf 'Prompts: %s\n\n' "$PROMPTS_FILE"

{
  prompt_number=1

  while IFS= read -r prompt || [[ -n "$prompt" ]]; do
    printf 'input prompt %d: %s\n' "$prompt_number" "$prompt" >&2
    printf '%s\n' "$prompt"
    sleep 0.02
    prompt_number=$((prompt_number + 1))
  done < "$PROMPTS_FILE"
} | dotnet run --project "$PROJECT"
