# Review — TASK-0006

## Result

PASS WITH RISKS

## What changed

- `Manager_Chat.cs`: rewritten to use one static UI bubble, no per-message `Instantiate`/`Destroy`; typing completes in 0.2s total with one-shot SFX; player lines with choices show hold buttons instead of a normal bubble.
- `ChatTopic.cs` + `ContentChat`: added `ChatChoice` and optional `choices` list.
- `ChatTopicDay1.asset` / `ChatTopicDay2.asset`: added two cosmetic choices to every `isMC: 1` line (20 + 15 lines).
- `ChatHoldOption.cs` (new): hold button with Image Filled progress and white→gray background lerp.
- `TypingText` + `StoryManager` + `Phonemanager`: typing SFX played once per text start, no per-character loop.
- Scene `_agent`: added `Chat UI` under `Canvas HUD`, one static bubble, three hold options, and wired all references including `deep_text.wav`.

## Acceptance criteria

- [x] Compile clean.
- [x] No Instantiate left in Manager_Chat.
- [x] Typing duration 0.2s total.
- [x] Choices are cosmetic only.
- [x] Typing SFX once per text in all text systems.
- [x] Scene fileID references valid.

## Regression check

- Related feature: phone history, NPC entrance chat trigger, story typewriter.
- Result: `historyChat` and all public entry points kept, so call sites still resolve.

## Verification evidence

- Compile: `dotnet build Seybey10.sln --no-restore` — 0 error, 0 warning.
- Structure: 1324 docs, 0 duplicate/missing IDs, 0 bad GUIDs.
- Manual flow: pending.

## Known issues

- Shared ChatTopic assets now contain choices, so production scenes using them will see the same cosmetic options if re-wired to the new chat UI.
- If Unity had the scene open during file edits, it may overwrite YAML again; close/reopen the scene before playtesting.
- Root cause of missing options: recursive `ContentChat.choices` broke Unity serialization. Fixed with flat `ChatChoice`; do not reintroduce recursive serialized lists.
- Generic repeated options were caused by `replaceAll` during asset authoring. Replaced with per-line contextual options (Day1: 20 lines/41 options, Day2: 15 lines/33 options).
- After a choice hold, the chosen text is no longer shown as a bubble; an NPC feedback line `"..."` is shown instead, interactions are disabled, and the conversation closes after the feedback delay.
- Hold duration and colors are defaults; tune in Inspector after playtest.

## Follow-up tasks

- Playtest NPC chat, click-next, and each hold option in Unity.
