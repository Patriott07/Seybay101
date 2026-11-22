# Status — TASK-0004

## Current phase

Implementation

## Completed

- [x] Audit scene objects, target NPC, GameEvent, and DOTween patterns.
- [x] Write plan.md.
- [x] Add `GameEvent.OnPaperPropagandaGiven`.
- [x] Add `DocPropagandaClick` and `PaperPropagandaController` scripts (+ meta).
- [x] Wire scene `_agent`: marker target, inactive `Paper Propaganda` object, collider + handler on `Doc Propaganda`.
- [x] Compile and verify scene references.
- [x] Fix invalid 31-digit GUID in `PaperPropagandaController.cs.meta` and restore scene component reference after Unity dropped it.

## In progress

- Implement scripts and scene wiring.

## Blockers

None.

## Changed files

- `Docs/tasks/TASK-0004-propaganda-paper/task-plan.md`
- `Docs/tasks/TASK-0004-propaganda-paper/task-status.md`

## Verification evidence

- Compile: `dotnet build Seybey10.sln --no-restore` — 0 error, 0 warning.
- Scene: 332 GameObject, 0 duplicate IDs, 0 missing referenced IDs, 4 roots unchanged.
- New script refs resolve; `Paper Propaganda` starts inactive; Doc collider starts enabled.
- Manual playtest: not run (Unity Editor unavailable from CLI).

## Decisions and deviations

- Kertas disiapkan di Editor (nonaktif) lalu diaktifkan, bukan di-`Instantiate`.
- Kertas di-`SetActive(false)` setelah selesai, bukan `Destroy`, agar bisa dipakai ulang tanpa alokasi runtime.
- Marker target dibuat sebagai Transform agar bisa diatur di Inspector.
