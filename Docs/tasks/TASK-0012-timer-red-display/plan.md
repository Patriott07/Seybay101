# TASK-0012 — Timer red display threshold

## Goal

Mengubah warna teks timer ketika jam tampilan mencapai threshold yang dapat diedit di Inspector.

## User behavior

Teks timer tetap memakai warna awal sampai jam tampilan mencapai `redDisplayHour`, lalu berubah ke `redDisplayColor`.

## Evidence

- Code/asset: `Assets/Scripts/Game/Timer.cs` menghitung jam tampilan dari `displayStartHour`, `displayEndHour`, dan progress timer.
- Current gap: Timer belum memiliki threshold atau perubahan warna.

## Scope

### In scope

- Menambah field public `redDisplayHour` dan `redDisplayColor`.
- Mengubah warna `timerText` berdasarkan jam tampilan saat timer berjalan.

### Out of scope

- Perubahan scene, prefab, save/load, atau aturan gameplay lain.

## Technical approach

Hitung jam tampilan melalui helper bersama `FormatDisplayTime()`, lalu bandingkan dengan threshold dan pilih warna threshold atau warna awal teks.

## Files expected to change

- `Assets/Scripts/Game/Timer.cs`
- `Docs/tasks/TASK-0012-timer-red-display/plan.md`
- `Docs/tasks/TASK-0012-timer-red-display/status.md`
- `Docs/tasks/TASK-0012-timer-red-display/review.md`

## Interfaces and state

- Public API/type changes: Dua field public baru pada `Timer` untuk Inspector.
- Runtime state changes: Warna `timerText` berubah selama timer berjalan.
- Save/load impact: Tidak ada.
- Scene/Inspector impact: Field baru muncul dengan default `20` dan `Color.red`; scene tidak diubah.
- Events and dependencies: Tidak ada perubahan.

## Invariants

- Format waktu dan durasi timer tetap sama.
- Warna awal teks dipulihkan ketika berada sebelum threshold.

## Risks

- Unity Editor/compile tidak tersedia dari pemeriksaan shell ini; verifikasi compile penuh perlu dilakukan di Unity.

## Approval gate

- Required: No
- Reason: Perubahan lokal pada satu script dan tidak mengubah scene, prefab, data, atau kontrak subsystem.
- Approval: Not required.

## Acceptance criteria

- [x] `redDisplayHour` bertipe `float` dan terlihat di Inspector.
- [x] `redDisplayColor` terlihat di Inspector dan dipakai saat threshold tercapai.
- [x] Timer kembali memakai warna awal sebelum threshold.
