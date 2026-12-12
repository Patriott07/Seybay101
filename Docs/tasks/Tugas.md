PERAN
Kamu adalah software architect + technical writer. Tugasmu: membaca codebase game di workspace ini,
lalu menghasilkan SATU file Word (.docx) laporan "Software System Design & Architecture Analysis"
untuk mata kuliah Workshop Produksi Game (Politeknik Elektronika Negeri Surabaya).

ATURAN UTAMA (WAJIB)
1. Semua isi laporan harus berdasarkan implementasi AKTUAL di codebase, bukan asumsi atau desain ideal.
2. Setiap sistem, komponen, state, event, dan diagram harus bisa ditelusuri ke kode:
   cantumkan path file + nama class/fungsi (dan nomor baris bila memungkinkan).
3. Jangan mengarang. Jika sesuatu tidak ditemukan di kode, tulis "tidak ditemukan di implementasi".
4. Jika ada ketidaksesuaian antara yang seharusnya (konsep/GDD/komentar) dan yang diimplementasikan,
   catat sebagai TEMUAN di bagian System Evaluation Report.
5. Bahasa: Indonesia formal. Istilah teknis boleh tetap Inggris (state machine, coupling, dll).

LANGKAH KERJA
Tahap 1 - Eksplorasi: telusuri seluruh struktur project (engine: [Unity/Godot/Unreal/dll], bahasa: [C#/GDScript/C++]).
  Baca semua script/class/scene/prefab/autoload/singleton yang relevan. Petakan entry point dan alur eksekusi.
Tahap 2 - Tulis ringkasan temuan mentah (daftar sistem, class, dependensi) ke file sementara
  agar konsisten, lalu lanjut menyusun laporan.
Tahap 3 - Buat diagram (lihat bagian DIAGRAM).
Tahap 4 - Susun dokumen .docx sesuai FORMAT di bawah.
Tahap 5 - Cek ulang: setiap klaim di laporan punya rujukan file/class. Ringkas di akhir
  hal apa yang belum pasti atau perlu saya verifikasi.

STRUKTUR ISI LAPORAN (urut sesuai brief)
Cover
Alat dan Bahan (engine, bahasa, IDE, tools diagram)
A. Tujuan Pembelajaran
B. Dasar Teori (singkat: system decomposition, state machine, sequence diagram, coupling & cohesion)
C. Gambaran Umum Game (genre, core loop singkat)

1. System Inventory
   Tabel: No | Sistem/Subsistem | Fungsi | Tanggung Jawab | Batas Sistem | Lokasi di Codebase
2. System Decomposition & Batas Antar Sistem
3. System Behavior
   - Input & output tiap sistem utama
   - Gameplay/business rules (berasal dari kode, sebutkan lokasi)
   - State & state transition, event pemicu
   - Penanganan kondisi khusus & kegagalan (null check, edge case, game over, dll)
4. Structural Design
   - Komponen, tanggung jawab, hubungan antar komponen
   - Pengelolaan data & state (singleton, ScriptableObject, autoload, save data, dll)
5. System Interaction & Dependencies
   - Dependensi antar sistem, mekanisme komunikasi (direct call, event/delegate/signal, singleton, message)
   - Data yang dipertukarkan
   - Urutan interaksi pada skenario gameplay (minimal 2-3 skenario utama)
6. Implementation Mapping
   Tabel: Sistem | Script/Class/Module | Komponen Engine (GameObject/Node/Scene) | Tanggung Jawab di Kode | Fungsi Kunci
   + penelusuran alur eksekusi program dari entry point sampai gameplay loop
7. System Evaluation Report
   - Ketepatan pembagian tanggung jawab
   - Coupling & cohesion (per sistem, beri penilaian + alasan + bukti kode)
   - Redundansi implementasi
   - Konsistensi pengelolaan data & state
   - Potensi masalah maintainability
   - Ketidaksesuaian dokumentasi vs implementasi
   Tabel temuan: ID | Temuan | Lokasi (file:baris) | Dampak | Saran Perbaikan | Prioritas
8. Kesimpulan

DIAGRAM (wajib, semua dirender jadi gambar PNG dan disisipkan ke docx dengan caption)
- System Architecture Diagram (hubungan antar sistem)
- Component Diagram (1 per sistem utama; struktur internal)
- State Machine Diagram (untuk sistem yang punya state: mis. game state, player, enemy, UI/flow; pilih yang relevan)
- Sequence Diagram (min. 2-3 skenario gameplay nyata, mis. start game, player menyerang/menerima damage, game over)
Gunakan Mermaid atau PlantUML (render ke PNG dengan tool yang tersedia; kalau tidak ada tool,
buat dengan Python matplotlib/graphviz). Pastikan label di diagram memakai nama class/fungsi asli dari kode,
teks terbaca, lebar maksimal sesuai halaman. Setiap diagram diberi penjelasan singkat dan rujukan kode di bawahnya.

FORMAT DOKUMEN (ikuti gaya laporan praktikum saya sebelumnya: [path PDF laporan lama])
- Ukuran A4, font Times New Roman 12 pt, spasi 1.15-1.5, teks rata kiri/justify.
- Halaman cover (center, bold, kapital):
    LAPORAN WORKSHOP PRODUKSI GAME
    SOFTWARE SYSTEM DESIGN & ARCHITECTURE ANALYSIS
    [logo PENS di tengah: assets/logo_pens.png]
    [Nama Game]
    [Daftar anggota kelompok: NAMA (NRP)]
    PROGRAM STUDI SARJANA TERAPAN TEKNOLOGI GAME
    JURUSAN TEKNOLOGI MULTIMEDIA KREATIF
    POLITEKNIK ELEKTRONIKA NEGERI SURABAYA
    [Tahun]
- Setelah cover: page break, lalu isi.
- Heading bab pakai huruf/angka bold seperti "A. Tujuan Pembelajaran", "1. System Inventory",
  sub-poin bernomor "1.1, 1.2" dengan kalimat deskriptif orang pertama jamak ("kami membuat...", "kami menelusuri...").
- Untuk potongan kode: tampilkan snippet pendek (font monospace, ukuran 10), lalu paragraf "Penjelasan:"
  di bawahnya (pola yang sama dengan bagian "Code Analisa" di laporan saya).
- Tabel dengan border jelas, header bold dengan shading abu-abu muda.
- Gambar/diagram di tengah, ada caption "Gambar X. ..." dan tabel "Tabel X. ...".
- Nomor halaman di footer.

OUTPUT
- Simpan sebagai /outputs/Laporan_System_Design_[NamaGame].docx (gunakan skill/tool docx bila tersedia,
  atau python-docx / docx-js).
- Simpan juga folder diagram sumber (.mmd/.puml + .png) agar bisa direvisi.
- Setelah selesai, beri ringkasan: daftar sistem yang ditemukan, jumlah temuan evaluasi, dan
  daftar bagian yang kurang yakin / perlu saya cek manual.