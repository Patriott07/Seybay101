# Review — TASK-0003

## Result

PASS WITH RISKS

## What changed

- Added `HoverOutline` (`Assets/Scripts/Game/HoverOutline.cs`): shows/hides an existing `SpriteOutlineEffect` via thickness+alpha on `OnMouseEnter`/`OnMouseExit`, suppresses it when `DeskViewController.IsViewOpen` for opted-in objects, validates `SpriteRenderer`, and creates nothing at runtime. The component is never disabled, avoiding `RestoreMaterial()` clearing the sprite material.
- Scene `_agent`: Passport/Ticket outline overrides set to off by default with cyan hover style; `HoverOutline` attached to their prefab-instance roots with `abaikanSaatDeskView = 1`.
- Scene `_agent`: 4 stamps, 2 Rules, 2 Panduan receive `SpriteOutlineEffect` (off) + `HoverOutline` (desk-view suppression off).

## Acceptance criteria

- [x] `HoverOutline` compiles cleanly.
- [x] Passport/Ticket outline follows hover and is suppressed in Desk View (by `abaikanSaatDeskView`).
- [x] Stamps/Rules/Panduan outline follows hover.
- [x] No `Instantiate`/`AddComponent` in new script.
- [x] All wired targets have `SpriteRenderer`.
- [x] Scene fileID references remain valid.

## Regression check

- Related feature: `HoverEfek`, `HoverTooltipTrigger`, `DeskViewTrigger`, `StampHybridController`.
- Result: no changes to those scripts; only outline component enable state is toggled at runtime.

## Verification evidence

- Compile: `dotnet build Seybey10.sln --no-restore` — 0 error, 0 warning.
- Structure: 332 GO, 0 duplicate IDs, 0 dangling components, 0 hierarchy mismatches, 4 roots.
- References: 10 `HoverOutline` → 10 resolvable outline targets.
- Manual flow: not run (Unity Editor unavailable from CLI).

## Known issues

- Production scene `Day 1 Atmosphere.unity` and prefab assets were not modified, so the hover outline is only wired in `_agent`. User must opt in other scenes or grant permission to edit prefabs.
- Outline color/thickness chosen as a neutral cyan; tune in Inspector after playtest.
- `OnMouseEnter` requires the object layer to be included in the active camera event mask.

## Follow-up tasks

- Playtest in Unity: hover each wired object, open Desk View and confirm Passport/Ticket outline stays off.
- If wanted, wire the same components in production scenes/prefabs.
