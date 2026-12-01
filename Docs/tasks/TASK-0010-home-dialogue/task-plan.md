# TASK-0010 — Home Dialogue, Inventory & Door Confirm

## Goal

Melengkapi scene `Home_agent`: klik keluarga → dialog → tombol Give `{name}` / Leave; inventory barang bisa diberikan dan mengubah stat; pintu keluar memunculi popup konfirmasi "Pergi Berbelanja?".

## Scope

- In: klik karakter, dialog singkat dengan typing 0,2 dtk, inventory 3 item contoh, Give/Leave, popup konfirmasi pintu.
- Out: scene Shop, katalog harga, keranjang, kasir, save inventory (menyusul Setelah scene Shop ada).

## Files

- `Assets/Scripts/Game/Home/FamilyMemberView.cs` (update)
- `Assets/Scripts/Game/Home/HomeItem.cs`
- `Assets/Scripts/Game/Home/HomeInventory.cs`
- `Assets/Scripts/Game/Home/FamilyDialogueController.cs`
- `Assets/Scripts/Game/Home/InventoryPanelController.cs`
- `Assets/Scripts/Game/Home/ConfirmPopupController.cs`
- `Assets/Scenes/Abdi Serius/Home_agent.unity`

## Acceptance

- [ ] Klik karakter → panel dialog muncul dengan nama + teks.
- [ ] Give menampilkan inventory; pilih item → stat berubah, item berkurang.
- [ ] Leave menutup dialog.
- [ ] Klik pintu → popup "Pergi Berbelanja?" dengan Yes/No.
- [ ] Compile & scene valid.
