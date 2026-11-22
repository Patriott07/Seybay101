# TASK-0002 — Scene Hierarchy Cleanup

## Goal

Merapikan hierarchy `Assets/Scenes/Abdi Serius/Day 1 Atmosphere_agent.unity` agar mudah dikembangkan tanpa mengubah perilaku runtime yang sudah berjalan.

## User behavior

Developer membuka scene `_agent` dan melihat group jelas (`00_Systems`, `01_UI`, `02_World`, `03_NPC`) dengan nama objek yang tidak ambigu. Tidak ada perubahan visual/urutan eksekusi yang terlihat saat play.

## Evidence

- Code/asset: 11 child langsung `Main Scene` dikelompokkan; 3 NPC visual duplikat dan 3 kamera tak terpakai diberi group khusus.
- Audit dependensi: tidak ada `GameObject.Find`/`transform.Find` pada objek yang akan di-rename; satu-satunya lookup nama adalah child `Icon` pada prefab tooltip (tidak disentuh).
- Risiko utama: `StampHybridController` menghapus `locationStamp.GetChild(0)`; urutan child tidak diubah.
- Risiko utama 2: `BookPanelController` bergantung pada `IsChildOf` dan sibling order; halaman rulebook tidak dipindah.

## Scope

### In scope

- Edit scene `_agent` saja (diizinkan oleh user).
- Tambah group Transform baru dengan posisi/rotasi identity di bawah `Main Scene`.
- Pindahkan child level atas ke group tersebut.
- Rename 5 objek ambiguous (trailing space, `Manager`, `Cahaya`, `Cams`, `Object`, `Posisi Spawn Npc`, `PlaceHolder Tempat Barang`).
- Group NPC visual duplikat dan kamera tak terpakai.

### Out of scope

- Scene produksi `Day 1 Atmosphere.unity` dan scene lain.
- Prefab, ScriptableObject, save data, economy, trust, rules, event.
- Mengubah `m_IsActive`, urutan child kritis, atau referensi Inspector (fileID dipertahankan).
- Refactor script runtime (termasuk `Instantiate`/`AddComponent` yang sudah ada).

## Technical approach

- Ubah hanya `m_Father` dan `m_Children` di YAML; fileID objek tidak berubah sehingga semua referensi Inspector tetap valid.
- Semua group baru memakai `Transform` dengan `m_LocalPosition: 0`, `m_LocalRotation: identity`, `m_LocalScale: 1` → world transform child tidak berubah.
- Tidak menyentuh `SceneRoots` karena tidak menambah/menghapus root.

## Files expected to change

- `Assets/Scenes/Abdi Serius/Day 1 Atmosphere_agent.unity`
- `Docs/tasks/TASK-0002-scene-hierarchy-cleanup/task-status.md`
- `Docs/tasks/TASK-0002-scene-hierarchy-cleanup/task-review.md`

## Interfaces and state

- Public API/type changes: none.
- Runtime state changes: none.
- Save/load impact: none.
- Scene/Inspector impact: hierarchy dan nama objek pada scene `_agent`; referensi fileID dipertahankan.
- Events and dependencies: none.

## Invariants

- Semua referensi `fileID` yang ada tetap resolvable.
- World position/rotasi/scale semua objek tidak berubah.
- Urutan child pada `locationStamp`, rulebook, dan container item tidak diubah.
- Scene produksi dan build settings tidak berubah.

## Risks

- Human error saat edit YAML 33k baris → dimitigasi dengan verifikasi parser struktur dan diff referensi fileID.
- Unity mungkin menuliskan ulang format saat scene dibuka; perubahan bersifat struktural standar.

## Approval gate

- Required: Yes.
- Reason: task mengubah scene Unity.
- Approval: user meminta eksplisit pada 2026-11-22, hanya untuk file berpenanda `_agent`.

## Acceptance criteria

- [x] Audit dependensi nama/parent selesai.
- [ ] Group `00_Systems`, `01_UI`, `02_World`, `03_NPC` terbentuk.
- [ ] NPC variants dan unused cameras dikelompokkan.
- [ ] Objek dengan nama trailing space dan nama ambiguous di-rename.
- [ ] Jumlah GameObject dan fileID tidak berubah.
- [ ] Semua referensi fileID lama masih ada di scene.
- [ ] Compile Unity / dotnet build tidak menambah error.
