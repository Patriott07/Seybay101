# Status — TASK-0009

## Current phase

Implementation

## Completed

- [x] Audit schema `FamilyMemberStatus` and mesh primitive references.
- [x] Write plan.md.
- [x] Add `FamilyMemberView` and `FamilyStatusPopup` scripts (+ meta).
- [x] Create `Home_agent.unity` with camera, light, EventSystem, Canvas popup, and 3 family members.
- [x] Compile and validate scene structure.
- [x] Add `HomeRoomNavigator` with 4 camera anchors (Room A-D) and left/right UI arrow buttons.
- [x] Add `Interactable3D` plus `Seybay/Outline White` shader/material; place Radio, Jendela, Kulkas, Pintu Keluar as 3D props with inactive outline child activated on hover.
- [x] Fix invisible outline: invalid 33-digit GUIDs on shader/material made assets unresolvable; replaced inverted-hull approach with `Seybay/Interactable Highlight` rim shader + `MaterialPropertyBlock` toggling `_Highlight` on hover.

## In progress

- Scripts + Home scene.

## Blockers

None.

## Changed files

- `Docs/tasks/TASK-0009-home-hover/task-plan.md`
- `Docs/tasks/TASK-0009-home-hover/task-status.md`

## Verification evidence

- Compile: `dotnet build Seybey10.sln --no-restore` — 0 error, 6 existing warnings.
- Scene: 88 docs, 0 duplicate IDs, 0 missing refs, 0 invalid GUIDs.
- 3 `FamilyMemberView` components, 1 `FamilyStatusPopup`, 1 `HomeRoomNavigator`, and 4 `Interactable3D` props wired.
- Scene: 158 docs, 0 duplicate/missing IDs, 0 bad GUIDs, 16 roots.
- Manual playtest: not run (Unity Editor unavailable from CLI).

## Decisions and deviations

- Cicilan ini hanya hover + popup; dialog/Give/Leave menyusul.
- 3 anggota keluarga diambil dari dokumentasi existing: Nasya, Virly, Kraisa (Aldo = player).
- Popup memakai Canvas Overlay singleton, diposisikan dari world position karakter.
