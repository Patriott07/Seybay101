# TASK-0003 — Hover Outline for Interactive Items

## Goal

Item interaktif (bisa diklik/ditekan/di-drag) menampilkan `SpriteOutlineEffect` hanya saat mouse hover. Outline mati saat mouse keluar dan diabaikan pada paspor/tiket ketika Desk View / kamera `Scene Pasport & Ticket` aktif.

## User behavior

- Mouse di atas paspor, tiket, stempel, rulebook, atau panduan → outline menyala.
- Mouse keluar → outline mati.
- Saat kamera fokus ke `Scene Pasport & Ticket` (Desk View), paspor dan tiket tidak menyalakan outline meski mouse di atasnya.
- Tidak ada objek baru yang dibuat saat runtime.

## Evidence

- `Assets/RoamMoon/SimpleOutline/Scripts/SpriteOutlineEffect.cs`: `[RequireComponent(typeof(SpriteRenderer))]`, kontrol via `enabled`; shader `Roam Moon/Simple Outline`.
- Contoh existing: `Passport/view` dan `Ticket/view` sudah punya `SpriteOutlineEffect` sebagai added component di scene `_agent`.
- `DeskViewController.IsViewOpen` = status kamera Desk View (`Scene Pasport & Ticket`).
- Pola suppression existing: `HoverEfek.HoverDilarang` dan `HoverTooltipTrigger.DilarangDiDesk`.
- Audit: objek target memiliki `Collider2D` + `SpriteRenderer`; tidak ada lookup nama pada objek yang diubah.

## Scope

### In scope

- Script baru `Assets/Scripts/Game/HoverOutline.cs` + `.meta`.
- Pasang `SpriteOutlineEffect` dan `HoverOutline` di scene `_agent` untuk: Passport, Ticket, 4 stempel, 2 Rules, 2 Panduan.
- Set outline default mati, menyala saat hover.
- Flag `abaikanSaatDeskView = 1` hanya untuk Passport dan Ticket.

### Out of scope

- Prefab `Passport.prefab` / `Ticket.prefab` (dilarang diedit agent).
- Scene produksi `Day 1 Atmosphere.unity` dan scene lain.
- Mengubah perilaku klik, drag, tooltip, warna hover lama, atau ekonomi.
- Runtime `Instantiate` / `new GameObject` / `AddComponent`.

## Technical approach

- `HoverOutline` hanya mereferensikan `SpriteOutlineEffect` yang sudah ada (self atau child); tidak membuat komponen/objek.
- `OnMouseEnter` / `OnMouseExit` mengubah `targetOutline.enabled`.
- `Update` mematikan outline jika `abaikanSaatDeskView && DeskViewController.IsViewOpen`.
- `Awake` mematikan outline saat play dimulai; validasi `SpriteRenderer` dengan warning bila tidak ada.

## Files expected to change

- `Assets/Scripts/Game/HoverOutline.cs`
- `Assets/Scripts/Game/HoverOutline.cs.meta`
- `Assets/Scenes/Abdi Serius/Day 1 Atmosphere_agent.unity`
- `Docs/tasks/TASK-0003-hover-outline/task-plan.md`
- `Docs/tasks/TASK-0003-hover-outline/task-status.md`
- `Docs/tasks/TASK-0003-hover-outline/task-review.md`

## Interfaces and state

- Public API/type: `HoverOutline` baru, field Inspector.
- Runtime state: hanya `SpriteOutlineEffect.enabled` per objek.
- Save/load: tidak ada.
- Scene/Inspector: referensi komponen di scene `_agent` perlu tetap valid.
- Events: tidak menambah event statis.

## Invariants

- Tidak ada objek/komponen baru yang dibuat saat runtime.
- `SpriteOutlineEffect` hanya aktif selama hover dan tidak terhalang.
- Semua fileID existing tetap resolvable.
- Tidak mengubah scene produksi atau prefab.

## Risks

- `OnMouseEnter` bergantung Collider2D dan layer camera; sudah diverifikasi keberadaannya.
- Outline pada child `view` tidak punya Collider2D; trigger dipasang di root yang punya Collider2D.
- Perubahan YAML pada prefab instance harus melalui `m_AddedComponents`.

## Approval gate

- Required: Yes (menambah public runtime type + mengubah scene).
- Approval: user meminta eksplisit fitur ini; hanya scene `_agent` yang diubah.

## Acceptance criteria

- [ ] `HoverOutline` compile tanpa error.
- [ ] Passport & Ticket outline menyala saat hover, mati saat exit.
- [ ] Passport & Ticket outline tetap mati saat Desk View aktif.
- [ ] Stempel/Rules/Panduan outline menyala saat hover.
- [ ] Tidak ada `Instantiate`/`AddComponent` baru di script baru.
- [ ] Semua target memiliki `SpriteRenderer`.
- [ ] Scene `_agent` tetap valid (fileID referensi tidak rusak).
