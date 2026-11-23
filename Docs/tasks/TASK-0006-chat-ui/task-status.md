# Status — TASK-0006

## Current phase

Implementation

## Completed

- [x] Audit chat flow, bubble prefab, hold button, typing/audio.
- [x] Get design decisions from user.
- [x] Write plan.md.
- [x] Add `ChatChoice` schema and `choices` field; update ChatTopicDay1/Day2 assets.
- [x] Add `ChatHoldOption` component.
- [x] Rewrite `Manager_Chat` to single static UI bubble with 0.2s typing and choice flow.
- [x] Add one-shot typing SFX in Manager_Chat, TypingText/StoryManager, and Phonemanager.
- [x] Wire Chat UI (bubble + 3 hold options) into scene `_agent`.
- [x] Compile and verify scene structure.

## In progress

- Code + SO + scene wiring.

## Blockers

None.

## Changed files

- `Docs/tasks/TASK-0006-chat-ui/task-plan.md`
- `Docs/tasks/TASK-0006-chat-ui/task-status.md`

## Verification evidence

- Compile: `dotnet build Seybey10.sln --no-restore` — 0 error, 0 warning.
- Scene: 1324 docs, 0 duplicate IDs, 0 missing refs, 0 invalid GUIDs, 4 roots.
- `Manager_Chat` has no Instantiate; only singleton duplicate Destroy remains.
- SO: 20 player lines in Day1 and 15 in Day2 now have 2 generic cosmetic choices.
- Manual playtest: not run (Unity Editor unavailable from CLI).
- Bugfix: Unity rewrote scene and nulled UI/SFX refs; reassigned bubbleRoot, bubbleText, choiceButtons, typingSfx, sfxKetik.
- Bugfix: ChatTopic assets changed from `ChatChoice{text}` to `List<ContentChat>` choices (3 options per player line), matching history-chat structure; chosen option is now recorded to `historyChat`.
- Bugfix: cleared repeated voice clips in ChatTopicDay1/Day2; typing SFX now uses a short click clip, played once per text.
- Bugfix: `ChatHoldOption.Configure` auto-sizes button width from label preferredWidth (min 280, max 820); hold stays 0.6s.
- Bugfix: recursive `ContentChat.choices -> List<ContentChat>` hit Unity serialization depth limit 10, so choices were never deserialized. Replaced with flat `ChatChoice{text}`; assets converted back to `- text:` entries; chosen option is converted to a ContentChat when written to history. No recursive serialized types remain.
- Bugfix: Unity overwrote `Manager_Chat.typingSfx` with a leftover voice clip GUID; restored to `sfx_click botton.wav`.
- Bugfix: `RunConversation` now tracks the last line; for a final choice line it awaits the hold, shows the chosen text, waits for input, then hides. Added `hideDelayAfterLastLine = 0.5s`.
- Bugfix: Unity deleted/recreated Choice 1 with new fileIDs after a null reference; `choiceButtons[0]` reassigned to the regenerated `ChatHoldOption`.
- Bugfix: removed TMP `ForceMeshUpdate()` / `GetPreferredValues()` from `ChatHoldOption` and `PhoneBubble`; width now estimated from text length to avoid Unity Temp-allocator leak warnings.
- Contextual choices: rewrote all 35 player lines in ChatTopicDay1/Day2 with 1-3 options each. No generic options left.
- Choice feedback: after hold, `ShowChoiceFeedback()` disables all choices, shows a short NPC `"..."` bubble (0.8s), records it to history, and never re-shows the player's chosen text as a dialog bubble.

## Decisions and deviations

- Bubble chat dipindah ke UI Canvas penuh.
- Baris player lama diganti opsi, bukan ditampilkan sebagai prompt.
- ScriptableObject Day1/Day2 ikut diubah sesuai permintaan user; field baru bersifat opsional.
