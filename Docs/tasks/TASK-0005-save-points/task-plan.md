# TASK-0005 — Save Point Consolidation

## Goal

Penyimpanan game hanya terjadi di dua titik eksplisit: akhir shift dan akhir belanja. Save di tengah shift dan saat beli tiket per karakter dihapus.

## User behavior

- Denda/perubahan trust saat shift tidak langsung menulis file; state hanya bertahan di memori sampai shift selesai.
- Membeli tiket tidak langsung menulis file; file ditulis sekali setelah alur belanja selesai (Buy atau Later).
- Save saat akhir shift tetap berjalan seperti sebelumnya.

## Evidence

- `SaveManager.cs:46-52` — `SaveGame()` = `CaptureData()` + `JsonUtility.ToJson` + `File.WriteAllText`.
- `GameManager.cs:92` — save di `EndShiftAndLoadScene()` (shift selesai).
- `ShopManager.cs:143,163` — `AdvanceDay()` dipanggil saat Buy/Later lalu pindah scene.
- Call site lain ditemukan di `SaveManager.cs:183,211`, `EconomyManager.cs:60,76,93,111,119`, `GameManager.cs:109`.

## Scope

### In scope

- Hapus `SaveGame()` dari:
  - `SaveManager.PurchaseTicket()` dan `SaveManager.AdvanceDay()`.
  - `EconomyManager.ResetDataGame()`, `MulaiHariBaru()`, `KurangiUang()`, `KurangiTrust()`, `ResetTrustToMax()`.
  - `GameManager.NextDay()` (tanpa caller).
- Tambah `SaveManager.Instance.SaveGame()` di akhir `ShopManager.OnClickBuy()` dan `OnClickLater()`, setelah `AdvanceDay()` sebelum `LoadScene`.

### Out of scope

- `SaveManager.LoadSave()` auto-create saat file belum ada/invalid (lines 72,79) — tetap dipertahankan.
- `ApplyData()` dan `CaptureData()` — tidak diubah. `penalty`/`trust` tetap tertulis di JSON tetapi diabaikan saat load dan di-reset tiap awal shift.
- Schema `GameSaveState`, save path, format JSON, enkripsi, SO/rules, dan sistem ending.
- Scene/prefab, UI, economy rule values, dan event lain.

## Files expected to change

- `Assets/Scripts/Game/SaveSystem/SaveManager.cs`
- `Assets/Scripts/Game/Scene Koper/EconomyManager.cs`
- `Assets/Scripts/Game/GameManager.cs`
- `Assets/Scripts/Game/Choping/ShopManager.cs`
- `Docs/tasks/TASK-0005-save-points/*`

## Interfaces and state

- Public API: tidak berubah (`SaveGame`, `PurchaseTicket`, `AdvanceDay` tetap ada).
- Runtime state: uang/trust/penalty berubah tanpa write sampai save point.
- Save/load impact: berkurang frekuensi write; field yang tersimpan tidak berubah.
- Scene/Inspector: tidak ada.
- Events: tidak ada.

## Invariants

- Hanya dua titik gameplay yang memanggil `SaveGame()`: akhir shift dan akhir belanja.
- `PurchaseTicket()` tetap mencatat flag dan counter tiket di memori.
- `AdvanceDay()` tetap menaikkan hari dan memanggil `MulaiHariBaru()`.
- Trust/penalty tetap direset saat awal shift.

## Risks

- Jika game ditutup di tengah shift, uang/denda shift berjalan tidak tersimpan (sesuai intent user).
- `GameManager.currentDay` dan `SaveManager.currentDay` tetap bisa berbeda; tidak diperbaiki di task ini.

## Approval gate

- Required: No untuk detail implementasi; plan sudah disetujui user di percakapan.

## Acceptance criteria

- [ ] Tidak ada `SaveGame()` di EconomyManager, PurchaseTicket, AdvanceDay, atau NextDay.
- [ ] `SaveGame()` dipanggil di akhir shift.
- [ ] `SaveGame()` dipanggil sekali di akhir Buy dan sekali di akhir Later.
- [ ] Compile sukses.
