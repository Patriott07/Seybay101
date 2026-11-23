# TASK-0007 — Story Typing 0.2s

## Goal

Seluruh story di `Assets/Scripts/SO/Data/Story` selesai dalam 0,2 detik total per teks tanpa voice audio per baris.

## Evidence

- `TextContentSchema.textSpeed` dipakai `TypingText.cs:158` sebagai delay per karakter.
- 9 asset Story memakai `textSpeed: 0.03` (ada juga `0.05`/`0.07`) dan `audioSource` berisi clip.
- `TypingText.cs` memicu `OnAudioPlay` per baris; `StoryManager` memutarnya.

## Scope

- Ubah `TypingText` agar `textSpeed` = durasi total per baris, dibagi per karakter.
- Set `textSpeed: 0.2` dan `audioSource: {fileID: 0}` di 9 asset Story.
- Tidak mengubah scene, prefab, atau sistem lain.

## Files

- `Assets/Scripts/UI/TypingText.cs`
- 9 file `Assets/Scripts/SO/Data/Story/StoryData_*.asset`
- `Docs/tasks/TASK-0007-story-typing/*`

## Verification

- Compile sukses.
- Semua asset: `textSpeed: 0.2`, `nonzeroAudio = 0`.
