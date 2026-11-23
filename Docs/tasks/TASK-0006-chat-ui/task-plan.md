# TASK-0006 — Chat UI Single Bubble

## Goal

Chat NPC memakai satu bubble statis di UI Canvas; tiap dialog mengganti teks. Baris player menjadi 1-3 opsi hold-button yang tidak memengaruhi cerita. Typing 0,2 detik total per teks dengan SFX ketik sekali di awal.

## User behavior

- NPC bicara → bubble tampil, teks mengetik cepat, klik untuk lanjut.
- Baris player → 1-3 tombol opsi; tahan tombol sampai progress penuh, background berubah putih→abu, lalu lanjut ke baris berikutnya.
- Pilihan hanya kosmetik, tidak mengubah alur.
- SFX ketik terdengar sekali per teks, tidak berulang.

## Evidence

- `Manager_Chat.cs:497`Instantiate bubble tiap pesan; `:545,601`Destroy saat trim/fade.
- `Manager_Chat.cs:511-522` teks langsung tanpa typing; `:524-530` voice diputar sekali per bubble.
- `Manager_Chat.cs:245-259` next via Space/klik; `:261-299` hold Space untuk MC.
- `PhoneHoldButton.cs:26-49` mekanik hold + progress.
- `ChatTopicDay1.asset` / `Day2.asset` berisi `isMC: 1` tanpa opsi.
- `deep_text.wav` tersedia sebagai SFX ketik (guid `b90f18b2a3c26014587a8193551341a5`).

## Scope

### In scope

- `Manager_Chat`: bubble statis UI, hapus Instantiate/Destroy stack, typing 0,2 dtk total, SFX sekali.
- `ContentChat`/`ChatTopic` + asset Day1/Day2: tambah `choices` (1-3 opsi) untuk baris player.
- `ChatHoldOption.cs` baru: hold button dengan progress + color lerp.
- `TypingText` + `Phonemanager`: SFX ketik sekali di awal teks, tanpa loop per karakter.
- Scene `_agent`: panel chat UI (bubble + maksimal 3 opsi) dan referensi Inspector.

### Out of scope

- Scene produksi `Day 1 Atmosphere.unity` dan scene lain.
- Prefab bubble lama, sistem HP/chat lain selain SFX, perubahan cerita/ekonomi/save.

## Files expected to change

- `Assets/Scripts/Game/Rules Bilboard/Manager_Chat.cs`
- `Assets/Scripts/ScriptableObjects/ChatTopic.cs`
- `Assets/Scripts/Game/Rules Bilboard/ChatHoldOption.cs` + meta
- `Assets/Scripts/UI/TypingText.cs`
- `Assets/Scripts/Game/StoryManager.cs`
- `Assets/Scripts/Game/HP/Phonemanager.cs`
- `Assets/Scripts/SO/Data/Chat/ChatTopicDay1.asset`
- `Assets/Scripts/SO/Data/Chat/ChatTopicDay2.asset`
- `Assets/Scenes/Abdi Serius/Day 1 Atmosphere_agent.unity`
- `Docs/tasks/TASK-0006-chat-ui/*`

## Interfaces and state

- `ContentChat.choices` baru (opsional).
- `Manager_Chat` API publik tetap (`MulaiChatBaru`, `BersihkanChat`, `ClearHistory`, `historyChat`) agar call site tidak rusak.
- `ChatHoldOption.OnHoldCompleted` event baru.
- Save/load: tidak ada.

## Invariants

- Tidak ada `Instantiate` baru di `Manager_Chat`.
- `historyChat` tetap terisi untuk HP.
- Opsi tidak mengubah `ChatTopic` atau state game.
- Event di-unsubscribe saat nonaktif.

## Risks

- Perubahan schema SO berdampak ke scene produksi yang memakai asset sama; field baru opsional sehingga aman.
- UI Canvas butuh EventSystem + GraphicRaycaster yang sudah ada.
- Banyak YAML scene baru; verifikasi fileID wajib.

## Approval gate

- User menyetujui implementasi lengkap termasuk perubahan ScriptableObject.

## Acceptance criteria

- [ ] Compile sukses.
- [ ] Tidak ada Instantiate di Manager_Chat.
- [ ] Bubble statis berganti teks, typing 0,2 dtk.
- [ ] Opsi hold 1-3, background berubah, progress berjalan, tidak bercabang cerita.
- [ ] SFX ketik sekali per teks di semua sistem teks.
- [ ] Scene `_agent` referensi valid.
