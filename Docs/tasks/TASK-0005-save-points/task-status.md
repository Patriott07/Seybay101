# Status — TASK-0005

## Current phase

Implementation

## Completed

- [x] Audit save schema and all SaveGame call sites.
- [x] Get user approval for plan 1-3; plan 4-5 rejected.
- [x] Write plan.md.
- [x] Remove SaveGame from PurchaseTicket, AdvanceDay, EconomyManager (5 methods), and NextDay.
- [x] Add SaveGame at shop exit (OnClickBuy + OnClickLater) after AdvanceDay.
- [x] Verify remaining call sites and compile.

## In progress

- Consolidate SaveGame calls.

## Blockers

None.

## Changed files

- `Docs/tasks/TASK-0005-save-points/task-plan.md`
- `Docs/tasks/TASK-0005-save-points/task-status.md`

## Verification evidence

- Compile: `dotnet build Seybey10.sln --no-restore` — 0 error, 6 pre-existing warnings.
- Call-site audit: gameplay SaveGame only in `GameManager.cs:92` (shift end), `ShopManager.cs:144` (Buy), `ShopManager.cs:166` (Later). Auto-create writes in `SaveManager.cs:72,79` intentionally kept.
- Manual playtest: not run (Unity Editor unavailable from CLI).

## Decisions and deviations

- Auto-create save on first launch (LoadSave) intentionally left unchanged.
- `ApplyData()` intentionally left unchanged; trust/penalty are written but ignored on load and reset each shift.
- `GameManager.NextDay()` has no caller; its SaveGame call is removed as part of the two-save-point rule.
