# TASK-0014 — Chat choice response

## Goal

Menampilkan baris dialog NPC asli setelah pemain memilih balasan, bukan teks fallback `...`.

## Evidence

- `Manager_Chat.RunConversation()` memanggil `ShowChoiceFeedback()` setelah pilihan pemain.
- `ShowChoiceFeedback()` membuat `ContentChat` baru dengan `choiceFeedbackText`.
- Nilai default `choiceFeedbackText` adalah `...`.
- Baris dialog lanjutan sudah berada pada urutan `ChatTopic.messages[].chatLines`.

## Scope

- Hentikan penyisipan feedback global `...` sebagai dialog NPC.
- Biarkan loop memproses `ContentChat` berikutnya sebagai respons asli.
- Pertahankan field legacy di Inspector agar serialized scene lama tidak terganggu.

## Out of scope

- Mengubah schema `ChatChoice`.
- Mengubah asset `ChatTopicDay1` atau `ChatTopicDay2`.
- Menulis respons baru untuk percakapan yang memang tidak memiliki baris lanjutan.

## Files expected to change

- `Assets/Scripts/Game/Rules Bilboard/Manager_Chat.cs`
- `Docs/tasks/TASK-0014-chat-choice-response/plan.md`
- `Docs/tasks/TASK-0014-chat-choice-response/status.md`
- `Docs/tasks/TASK-0014-chat-choice-response/review.md`

## Approval gate

- Required: No
- Reason: Perubahan lokal pada alur coroutine; tidak mengubah scene, asset, schema, atau public contract.

## Acceptance criteria

- [x] Pemilihan opsi tidak lagi membuat dialog NPC berisi `...`.
- [x] Baris `ContentChat` berikutnya diproses normal oleh `RunConversation()`.
- [x] Asset percakapan existing tidak diubah.
