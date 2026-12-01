# TASK-0011 — Shop Scene, Bed Next Day, Money HUD

## Goal

Scene `Shop_agent` dengan stok barang, popup detail, keranjang, kasir; tempat tidur di Home untuk lanjut hari; HUD uang di pojok kanan atas Home & Shop.

## Changed

- Scripts baru: `MoneyHud`, `ShopStockController`, `ShopProductPopup`, `ShopCartController`, `DayAdvanceController`.
- `HomeInventory`: state inventory statis lintas scene + `AddPersistentItem`.
- `SaveManager`: `SpendMoney(int)`.
- `Home_agent`: bed + DayAdvance, Money HUD, fix referensi.
- `Shop_agent.unity` baru: 3 produk (Daging Sapi/Obat Batuk/Air Mineral) dengan stok, popup detail, cart 3 row, checkout, Money HUD.
- Follow-up: `SaveManager` ditambahkan ke Home & Shop (HUD/checkout awalnya gagal tanpa instance).
- Follow-up: Shop dapat 4 zone kamera + panah kiri/kanan (HomeRoomNavigator) dan pintu `ShopExitController.ReturnHome()` ke `Home_agent`.
- Follow-up: inventory kini ikut tersimpan di `game_save.json` lewat `SavedInventoryItem` + `SaveManager.CaptureData`, dipulihkan oleh `HomeInventory.RestoreFromSave()` saat Home dimuat.
- Follow-up: keranjang bisa pilih baris + tombol −/+/X; stok divalidasi; pembayaran tetap hanya di kasir.

## Verification

- Compile 0 error.
- Home: 290 docs, Shop: 166 docs, 0 duplicate/missing IDs/GUID invalid.
- SaveManager hadir di kedua scene; HUD uang & checkout kini punya instance.

## Known gaps

- Belum ada tombol +/-/hapus di UI keranjang (method `ChangeQuantity`/`Remove` sudah ada, tinggal wiring tombol).
- `Shop_agent` belum didaftarkan di build settings.
- HUD uang membaca `SaveManager.playerCash`; di Home perlu sinkron dengan `EconomyManager.money` saat save point.
- Playtest belum dijalankan.

## Acceptance

- [x] Scene Shop dibuat.
- [x] Stok divalidasi saat beli & dikurangi saat checkout.
- [x] Bed lanjut ke hari berikutnya.
- [x] HUD uang di dua scene.
