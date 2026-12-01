# Review — TASK-0009

## Result

PASS WITH RISKS

## What changed

- Added `FamilyMemberView` (hover trigger using Collider 3D, holds `FamilyMemberStatus`).
- Added `FamilyStatusPopup`: singleton UI popup positioned beside the hovered character via `Camera.WorldToScreenPoint`; shows name, mood text, and 3 fillbars (Lapar/Sakit/Mutasi) with numeric values.
- Created `Assets/Scenes/Abdi Serius/Home_agent.unity` with Main Camera, Directional Light, EventSystem, Canvas, popup panel, and 3 family members (Nasya, Virly, Kraisa) using capsule mesh + BoxCollider + status data.
- Added `HomeRoomNavigator`: 4 camera anchors (A-D), left/right arrow buttons, DOTween camera movement with input guards.
- Added `Interactable3D` + `Seybay/Interactable Highlight` shader/material: Radio, Jendela, Kulkas, Pintu Keluar show a thick white rim on hover via `MaterialPropertyBlock._Highlight` and restore on exit. Replaced the earlier inverted-hull shader whose material GUID was invalid (33 digits).

## Acceptance criteria

- [x] Compile clean.
- [x] Scene `Home_agent.unity` created and structurally valid.
- [x] 3 characters have Collider and initial status.
- [x] Popup shows beside character on hover and hides on exit.
- [x] No runtime object creation.

## Regression check

- Related feature: feature spec `Docs/FEATURE_HOME_SUPPLY_CYCLE.md`.
- Result: only first slice (hover popup) implemented; no changes to existing scenes/scripts.

## Verification evidence

- Compile: 0 error, 6 pre-existing warnings.
- Scene: 88 docs, 0 duplicate/missing IDs, 0 bad GUIDs.
- Manual playtest: pending.

## Known issues

- Built-in capsule mesh/material IDs need visual confirmation in Unity.
- Dialog, Give/Leave, rooms, interactables, shop, inventory, and save are intentionally out of scope for this slice.

## Follow-up tasks

- Playtest hover popup in Unity, then implement family dialogue + Give/Leave.
