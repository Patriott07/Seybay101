# TASK-0004 — Propaganda Paper Interaction

## Goal

Klik `Doc Propaganda` mengeluarkan kertas propaganda di meja dengan animasi move + fade. Kertas bisa diberikan ke NPC (klik kiri) atau dibatalkan (klik kanan), lalu `Doc Propaganda` bisa diklik lagi.

## User behavior

1. Klik `Doc Propaganda` → kertas muncul dari posisi dokumen, bergerak ke target meja sambil fade-in. Dokumen tidak bisa diklik lagi selama kertas di meja.
2. Klik kiri kertas → kertas bergerak ke NPC target sambil fade-out, hilang, memicu `GameEvent.OnPaperPropagandaGiven`, dokumen aktif kembali.
3. Klik kanan kertas → kertas kembali ke `Doc Propaganda` sambil fade-out, hilang tanpa event, dokumen aktif kembali.

## Evidence

- Scene `_agent`: `Doc Propaganda` (GO 392724669) punya `SpriteRenderer` + Light2D, belum ada `Collider2D`/handler klik.
- `Tempat Propaganda` (transform 767220610) = induk dokumen; target kertas belum ada, akan disiapkan sebagai marker di Editor.
- NPC target: `NPC Visual (Active)` (transform 153555458), sesuai referensi `posisiNpc` di `NpcEntranceManager`.
- `GameEvent.cs` belum punya `OnPaperPropagandaGiven`; akan ditambahkan.
- Pola animasi existing: DOTween `DOMove` + `DOFade` di `DeskViewController`, `StampItem`, `LoseCondition`.
- Guard interaksi existing: `PhoneManager.IsInputTerkunci`, `Time.timeScale == 0f`.

## Scope

### In scope

- Tambah `OnPaperPropagandaGiven` ke `GameEvent.cs`.
- Script `DocPropagandaClick.cs` dan `PaperPropagandaController.cs`.
- Scene `_agent`: tambah marker target, objek `Paper Propaganda` (nonaktif, disiapkan di Editor), Collider2D + script pada `Doc Propaganda`.
- Animasi move + fade untuk muncul, beri ke NPC, dan batal.

### Out of scope

- Scene produksi/prefab lain.
- Perubahan ekonomi, trust, rule, save, atau event lain.
- Runtime `Instantiate` / `new GameObject` (kertas disiapkan di Editor lalu diaktifkan).
- Menghapus objek dengan `Destroy` saat selesai (kertas di-`SetActive(false)` agar bisa dipakai ulang).

## Technical approach

- `DocPropagandaClick` menonaktifkan collider sendiri saat kertas keluar, lalu diaktifkan lagi lewat callback dari kertas.
- `PaperPropagandaController.MunculDari(pos)` menaruh kertas di posisi dokumen, alpha 0, lalu `Sequence` joining `DOMove(target)` + `DOFade(1)`.
- Klik kiri/kanan memakai `Sequence` `DOMove` + `DOFade(0)`; `OnComplete` menonaktifkan kertas, memanggil callback dokumen, dan mengirim event hanya untuk klik kiri.
- Tidak ada objek/komponen baru yang dibuat saat runtime.

## Files expected to change

- `Assets/Scripts/Lib/GameEvent.cs`
- `Assets/Scripts/Game/DocPropagandaClick.cs` + `.meta`
- `Assets/Scripts/Game/PaperPropagandaController.cs` + `.meta`
- `Assets/Scenes/Abdi Serius/Day 1 Atmosphere_agent.unity`
- `Docs/tasks/TASK-0004-propaganda-paper/task-plan.md`
- `Docs/tasks/TASK-0004-propaganda-paper/task-status.md`
- `Docs/tasks/TASK-0004-propaganda-paper/task-review.md`

## Interfaces and state

- Public event: `GameEvent.OnPaperPropagandaGiven`.
- Public methods: `DocPropagandaClick.SetBisaDiklik(bool)`, `PaperPropagandaController.MunculDari(Vector3)`.
- Runtime state: aktif/nonaktif kertas, status collider dokumen, flag animasi.
- Save/load: tidak ada.
- Scene/Inspector: referensi manual harus diisi di scene `_agent`.

## Invariants

- Hanya satu kertas propaganda aktif di meja.
- Dokumen tidak bisa diklik selama kertas aktif.
- Event hanya dipicu sekali per siklus pemberian.
- Tidak ada runtime object creation.

## Risks

- Parent `Tempat Propaganda` punya skala non-uniform; posisi target harus ditentukan dalam world spacevia marker Transform.
- Klik kanan tidak memakai `OnMouseDown`; dibaca dari `Input.GetMouseButtonDown(1)` saat `OnMouseOver`.
- Unity Editor yang terbuka bisa menimpa perubahan YAML pada scene.

## Approval gate

- Required: Yes (public event + perubahan scene). Approval: user meminta eksplisit.

## Acceptance criteria

- [ ] Compile sukses.
- [ ] Event tersedia dan dipanggil saat klik kiri selesai.
- [ ] Animasi move + fade berjalan di tiga interaksi.
- [ ] Doc Propaganda kembali bisa diklik setelah dua jalur selesai.
- [ ] Tidak ada `Instantiate`/`new GameObject`/`AddComponent` di script baru.
- [ ] Scene referensi valid.
