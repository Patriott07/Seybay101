# Review — TASK-0005

## Result

PASS WITH RISKS

## What changed

- `SaveManager.cs`: removed `SaveGame()` from `PurchaseTicket()` and `AdvanceDay()`; updated stale comments. Auto-create in `LoadSave()` left unchanged as requested.
- `EconomyManager.cs`: removed `SaveGame()` from `ResetDataGame()`, `MulaiHariBaru()`, `KurangiUang()`, `KurangiTrust()`, `ResetTrustToMax()`.
- `GameManager.cs`: removed `SaveGame()` from unused `NextDay()`; kept it in `EndShiftAndLoadScene()`.
- `ShopManager.cs`: added one `SaveGame()` after `AdvanceDay()` in `OnClickBuy()` and one in `OnClickLater()`.

## Acceptance criteria

- [x] Only two gameplay save points remain: shift end and shop exit.
- [x] No SaveGame left in EconomyManager, PurchaseTicket, AdvanceDay, or NextDay.
- [x] Compile clean.

## Regression check

- Related feature: shop flow, shift end flow, economy penalties.
- Result: no API/schema/scene changes. Ticket flags still recorded in memory; trust/penalty still ignored on load and reset each shift.

## Verification evidence

- Compile: `dotnet build Seybey10.sln --no-restore` — 0 error, 6 existing warnings.
- Call-site audit: `GameManager.cs:92`, `ShopManager.cs:144`, `ShopManager.cs:166`; plus intentional auto-create `SaveManager.cs:72,79`.
- Manual playtest: pending.

## Known issues

- Closing the game mid-shift loses that shift's cash/penalty changes (intended).
- `GameManager.currentDay` vs `SaveManager.currentDay` mismatch remains out of scope.

## Follow-up tasks

- Playtest: verify `game_save.json` mtime changes only after shift end and after shop Buy/Later.
