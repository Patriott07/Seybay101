# Review — TASK-0004

## Result

PASS WITH RISKS

## What changed

- `GameEvent.cs`: added `public static Action OnPaperPropagandaGiven`.
- Added `DocPropagandaClick`: left-click spawns the prepared paper object, moves it from `Doc Propaganda`, fades it in, and disables the document collider.
- Added `PaperPropagandaController`: left-click moves/fades paper to `NPC Visual (Active)` then invokes `GameEvent.OnPaperPropagandaGiven`; right-click moves/fades paper back to `Doc Propaganda` without event. Both paths deactivate paper and restore document clickability.
- Scene `_agent`: added `Paper Propaganda Target` marker, inactive `Paper Propaganda` object with SpriteRenderer + BoxCollider2D, and BoxCollider2D + handler on `Doc Propaganda`.

## Acceptance criteria

- [x] Compile clean.
- [x] Event available and invoked only on successful left-click delivery.
- [x] Three interactions use DOTween move + fade.
- [x] Doc Propaganda restored after both left and right click paths.
- [x] No runtime Instantiate / new GameObject / AddComponent.
- [x] Scene references valid.

## Regression check

- Related feature: hover outline, NPC entrance, phone input lock.
- Result: new click handlers respect `PhoneManager.IsInputTerkunci` and `Time.timeScale == 0f`.

## Verification evidence

- Compile: `dotnet build Seybey10.sln --no-restore` — 0 error, 6 pre-existing warnings.
- GUID fix: `PaperPropagandaController.cs.meta` now has a valid 32-hex GUID; scene component `2300000015` restored with correct script reference and serialized fields.
- All identifiers rewritten in English (`SpawnFrom`, `GiveToNpc`, `Cancel`, `SetClickable`, `_deskTarget`, `_npcTarget`, etc.); scene serialized fields updated accordingly.
- Structure: 332 GO, 0 duplicate IDs, 0 missing referenced IDs, 4 roots.
- References: Doc handler and paper controller fields all resolve.

## Known issues

- Manual playtest not run; adjust `Paper Propaganda Target` marker position in Inspector to taste.
- Paper object is deactivated/reused instead of destroyed, so the same instance keeps its sprite reference.

## Follow-up tasks

- Playtest in Unity: click Doc, left-click paper, right-click paper; confirm event and document restore.
