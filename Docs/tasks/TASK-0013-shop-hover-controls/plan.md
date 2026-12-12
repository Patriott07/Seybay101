# TASK-0013 — Shop hover controls and feedback

## Goal

Memungkinkan pemain menambah/mengurangi item langsung dari object 3D toko dengan hover tooltip, klik kiri/kanan, audio, dan floating feedback.

## User behavior

- Hover pada object 3D yang memiliki `Interactable3D` dan terdaftar sebagai produk menampilkan nama, stok, serta indikator Add/Decrease.
- Klik kiri menambah satu item ke keranjang.
- Klik kanan mengurangi satu item dari keranjang.
- Aksi valid memutar feedback audio dan menampilkan `+1/-1 {nama barang}` di kanan cursor.
- Floating feedback diam selama 1 detik, lalu fade sambil bergerak ke atas.

## Evidence

- `Assets/Scenes/Abdi Serius/Shop_agent.unity` memiliki tiga product display dengan `Interactable3D` dan persistent call ke `ShopProductPopup`.
- `Assets/Scripts/Game/Home/Interactable3D.cs` sudah menangani hover dan klik kiri berbasis mouse polling.
- `Assets/Scripts/Game/Home/ShopCartController.cs` sudah memiliki `Add`, `ChangeQuantity`, dan state `_entries`.
- `Assets/Scripts/Game/Home/ShopProductPopup.cs` saat ini menjadi popup pembelian lama yang akan dilewati oleh kontrol baru.

## Scope

### In scope

- Hover tooltip produk pada `Shop_agent.unity`.
- Klik kiri/kanan untuk perubahan quantity keranjang.
- Feedback audio dan floating text.
- Referensi UI disiapkan di Hierarchy/Inspector; tidak membuat GameObject UI ketika runtime.

### Out of scope

- Perubahan harga, stok awal, checkout, save/load, atau scene selain `Shop_agent.unity`.
- Penghapusan asset popup lama sebelum kontrol baru terbukti stabil.

## Technical approach

- Tambahkan metadata/index produk yang dapat dibaca oleh controller shop.
- Perluas interaksi `Interactable3D` untuk memberi tahu controller tentang hover, left click, dan right click tanpa mengganggu interactable non-produk.
- Tambahkan controller shop interaction yang memegang referensi tooltip/floating feedback dan menggunakan `ShopCartController`.
- Reuse satu atau beberapa object floating text yang sudah berada di Canvas; animasi memakai DOTween/CanvasGroup dan tidak memakai `Instantiate`.
- Tooltip mengikuti posisi mouse pada Canvas dan hanya aktif selama hover produk.

## Files expected to change

- `Assets/Scripts/Game/Home/Interactable3D.cs`
- `Assets/Scripts/Game/Home/ShopCartController.cs` atau controller shop interaction baru
- `Assets/Scenes/Abdi Serius/Shop_agent.unity`
- `Docs/tasks/TASK-0013-shop-hover-controls/plan.md`
- `Docs/tasks/TASK-0013-shop-hover-controls/status.md`
- `Docs/tasks/TASK-0013-shop-hover-controls/review.md`

## Interfaces and state

- Public API/type changes: Event/callback untuk hover dan secondary click; metadata index produk.
- Runtime state changes: Quantity cart berubah satu per aksi; tooltip/floating UI state berubah.
- Save/load impact: Tidak ada sampai checkout.
- Scene/Inspector impact: Tambah object UI dan referensi manual pada controller.
- Events and dependencies: Mouse callbacks, `ShopStockController`, `ShopCartController`, `AudioManager`, DOTween.

## Invariants

- Quantity tidak boleh melebihi stok.
- Quantity tidak boleh turun di bawah nol; entry dihapus saat quantity menjadi nol.
- Object non-produk seperti pintu dan kasir tetap memakai behavior lama.
- Tidak ada pembuatan GameObject UI saat runtime.

## Risks and open decisions

- Scene harus diedit secara hati-hati karena memiliki banyak serialized file IDs.
- Ikon Add/Decrease perlu dipastikan: rencana awal memakai object `Image` yang direferensikan di tooltip; jika belum ada asset ikon yang sesuai, gunakan label `+` dan `−` yang tetap dapat diganti di Inspector.
- Klik kanan pada object 3D perlu dipastikan tidak berbenturan dengan input pause/phone.

## Approval gate

- Required: Yes
- Reason: Mengubah scene `_agent`, input behavior publik, dan referensi UI Inspector.
- Approval: Granted by user; implementation completed.

## Acceptance criteria

- [ ] Hover product menampilkan nama, stok, dan Add/Decrease indicator.
- [ ] Klik kiri/kanan mengubah cart quantity sesuai batas stok.
- [ ] Feedback audio dan floating text bekerja sesuai timing.
- [ ] Semua UI feedback sudah ada di Hierarchy dan tidak di-`Instantiate` saat start.
