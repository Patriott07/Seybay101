# TASK-0009 — Home Family Hover UI (Cicilan 1)

## Goal

Membuat scene `Home_agent.unity` dengan anggota keluarga 3D; hover karakter memunculkan popup di samping karakter berisi `FamilyMemberStatus` dengan fillbar untuk stat numerik.

## User behavior

- Mouse di atas anggota keluarga → popup muncul di samping karakter.
- Popup menampilkan nama, `starving`, `sick`, `mutasi` (fillbar 0–100) dan `mood` (teks).
- Mouse keluar → popup hilang.
- Belum termasuk dialog, Give/Leave, ruangan, atau toko.

## Evidence

- `Schema.cs:318-334` `FamilyMood` + `FamilyMemberStatus` sudah ada.
- `Docs/FEATURE_HOME_SUPPLY_CYCLE.md` berisi spesifikasi lengkap fitur rumah & toko.
- Constraint: mesh 3D asli, highlight outline putih tebal (dikerjakan di task berikutnya); tidak ada runtime object creation.

## Scope

### In scope

- Script `FamilyMemberView` (hover trigger pada Collider 3D).
- Script `FamilyStatusPopup` (singleton UI, posisi mengikuti karakter, isi fillbar).
- Scene `Home_agent.unity`: kamera, light, EventSystem, Canvas popup, 3 anggota keluarga (Nasya, Virly, Kraisa) dengan mesh capsule + Collider + status awal.

### Out of scope

- Dialog keluarga, Give/Leave, 4 ruangan, objek radio/jendela/kulkas/pintu, toko, inventory, save.

## Files expected to change

- `Assets/Scripts/Game/Home/FamilyMemberView.cs` + meta
- `Assets/Scripts/Game/Home/FamilyStatusPopup.cs` + meta
- `Assets/Scenes/Abdi Serius/Home_agent.unity`
- `Docs/tasks/TASK-0009-home-hover/*`

## Interfaces and state

- `FamilyMemberView` menyimpan `FamilyMemberStatus` (serialized) dan memanggil popup.
- `FamilyStatusPopup.Show(FamilyMemberView source)` / `Hide()`.
- Tidak ada static event baru; singleton lokal.
- Save/load: belum ada.

## Invariants

- Tidak ada `Instantiate`/`new GameObject`/`AddComponent` saat runtime.
- Popup disiapkan di Editor.
- Collider 3D wajib ada pada karakter.

## Risks

- Built-in mesh/material fileID harus benar agar capsule tampil.
- Posisi popup bergantung `Camera.WorldToScreenPoint`; kamera harus di-assign atau pakai `Camera.main`.

## Acceptance criteria

- [ ] Compile sukses.
- [ ] Scene `Home_agent.unity` valid dan bisa dibuka.
- [ ] 3 karakter punya status awal & Collider.
- [ ] Hover → popup muncul di samping karakter dengan fillbar benar.
- [ ] Mouse keluar → popup hilang.
