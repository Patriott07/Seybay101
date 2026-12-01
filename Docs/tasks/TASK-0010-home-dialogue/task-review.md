# Review — TASK-0010

## Result

PASS WITH RISKS

## What changed

- `FamilyMemberView`: click starts family dialogue; `ApplyItem` updates `FamilyMemberStatus` and refreshes the hover popup.
- New `HomeItem`/`HomeInventory` with 3 seeded items (Makanan Kaleng, Obat Batuk, Radio Bekas).
- New `FamilyDialogueController`: panel with name + 0.2s typed body line + Give `{name}` / Leave buttons.
- New `InventoryPanelController`: 3 item buttons; choosing one applies its effect, consumes the item, closes panels.
- New `ConfirmPopupController`: door click shows "Pergi Berbelanja?" with Ya/Tidak; Ya loads `Shop_agent`.
- Scene `Home_agent` extended with all panels and wiring.

## Acceptance criteria

- [x] Click character opens dialogue with name and typed text.
- [x] Give opens inventory; selecting an item changes stats and consumes it.
- [x] Leave closes dialogue.
- [x] Door opens confirm popup with Ya/Tidak.
- [x] Compile clean; scene structurally valid.

## Regression check

- Related: hover popup, room navigation, interactable outline. No changes to those scripts except FamilyMemberView/FamilyStatusPopup additions.

## Known issues

- `Shop_agent.unity` belum dibuat, jadi tombol Ya confirm belum punya scene tujuan.
- Inventory belum tersimpan di save (menyusul setelah scene Shop).
- Playtest belum dijalankan.

## Follow-up tasks

- Buat `Shop_agent.unity` (stok barang, keranjang, kasir) lalu sambungkan tombol Ya.
- Implement save untuk inventory/family/stock.
