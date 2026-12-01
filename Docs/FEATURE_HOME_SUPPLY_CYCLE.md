# Feature Spec — Home & Supply Cycle

**Status:** Design (belum diimplementasikan)
**Dibuat:** 2026-11-24
**Sumber:** Permintaan user; audit kode existing (`Schema.cs:318-334`, `GameSaveState.cs:7-18`, `ShopManager.cs:7`)
**Dokumen terkait:** `Docs/FEATURE_LIST.md`, `Docs/PROJECT_STATUS.md`, `Docs/TECHNICAL_DESIGN.md`

---

## 1. Tujuan

Mengganti alur setelah shift yang sekarang直接 `recap → scene berikutnya` menjadi siklus malam yang lengkap:

```text
Shift selesai
  → popup pendapatan
  → pulang ke rumah
  → interaksi keluarga & ruangan
  → keluar rumah (konfirmasi belanja)
  → minimarket (pilih barang, cek stok, keranjang)
  → kasir (bayar)
  → inventory rumah bertambah
  → balik rumah, beri barang ke keluarga sesuai prioritas
```

Fitur ini mengubah game dari sekadar inspeksi menjadi **supply-management simulator**.

---

## 2. Scene

Hanya scene baru ber-prefix `_agent` yang boleh dibuat/diedit (aturan `AGENTS.md`):

| Scene | Isi |
|---|---|
| `Assets/Scenes/Abdi Serius/Home_agent.unity` | Rumah 4 ruangan, anggota keluarga, objek interaktif (radio, jendela, kulkas), pintu keluar, inventory |
| `Assets/Scenes/Abdi Serius/Shop_agent.unity` | Minimarket + **kasir/checkout di scene yang sama** |

Kamera berpindah antar ruangan/zone di dalam scene (bukan `LoadScene` tiap ruangan).

---

## 3. Rumah (`Home_agent.unity`)

### 3.1 Anggota keluarga
- Anggota: Nasya, Virly, Kraisa (Aldo adalah player). Jumlah final masih perlu dikonfirmasi.
- Struct sudah ada di `Schema.cs:318-334`:

```csharp
public enum FamilyMood { Happy, Anxious, Depressed, Rebellious }

public struct FamilyMemberStatus
{
    public string name;
    public int starving;   // 0 kenyang – 100 kritis
    public int sick;       // 0 sehat – 100 silikosis stadium akhir
    public int mutasi;     // 0 murni – 100 mutasi total
    public FamilyMood mood;
}
```

- **Hover** karakter 3D → tampilkan panel stat lengkap (nama, starving, sick, mutasi, mood).
- **Klik** karakter → dialog khusus keluarga (sistem baru, bukan `Manager_Chat`).
- Setelah dialog selesai → dua tombol:
  - **Give `{name}` something** → buka inventory, pilih barang, berikan; kurangi inventory + perbarui stat terkait (mis. makanan menurunkan `starving`, obat menurunkan `sick`).
  - **Leave conversation** → tutup dialog.
- Prioritas pemberian barang ditentukan player.

### 3.2 Ruangan & objek
- 4 ruangan; kamera berpindah saat player menuju area/ruangan lain.
- Objek interaktif: **radio, jendela, kulkas, pintu keluar**.
- Mesh 3D asli. Highlight saat hover: **material outline putih tebal** (disiapkan di Editor, bukan runtime `AddComponent`).

### 3.3 Pintu keluar
- Klik pintu → popup konfirmasi: **"Pergi Berbelanja?"**
- Ya → pindah ke `Shop_agent.unity`.
- Tidak → tetap di rumah.

---

## 4. Minimarket & Kasir (`Shop_agent.unity`)

### 4.1 Display barang & stok
- Barang ditampilkan sebagai **objek mesh 3D** di rak/section.
- Hover → outline putih tebal (material highlight).
- Klik → popup detail:
  - Nama barang
  - Harga
  - **Stok tersedia**
  - Deskripsi & efek (mis. "mengganjal lapar", "menaikkan mood")
- Tombol **Add to cart** hanya aktif jika `stok > 0`.
- Jika stok 0 → tombol disabled / label "Stok habis"; player tidak bisa membeli sembarangan.

### 4.2 Skrip stok baru
Perlu komponen baru (mis. `ShopStockController`) yang mengatur:
- `ItemId`
- `StokAwal` / `StokSaatIni`
- validasi: tidak bisa menambah ke keranjang melebihi stok
- pengurangan stok saat checkout berhasil
- sinkronisasi dengan UI (teks "Stok: N")
- state stok **disimpan di save** (aturan restock per hari masih terbuka)

### 4.3 Keranjang
- Bisa menambah barang dari popup.
- Bisa **mengurangi jumlah** atau **menghapus item** dari keranjang.
- Menampilkan subtotal.

### 4.4 Kasir
- Berada di dalam scene `Shop_agent.unity` (zone kasir).
- Interaksi → bayar semua isi keranjang.
- Jika uang tidak cukup → popup warning.
- Jika berhasil:
  - kurangi uang
  - kurangi stok tiap item
  - pindahkan item ke **inventory rumah**
  - simpan state

### 4.5 Kembali ke rumah
- Setelah checkout → pindah ke `Home_agent.unity`.
- Inventory sudah berisi barang belian; player bisa memberikannya ke keluarga.

---

## 5. Data & Save

### 5.1 Katalog barang (ScriptableObject baru)
Misal `ShopItemDefinition`:

```text
id
nama
harga
stokAwal
deskripsi
efek:
  - targetStat (starving / sick / mutasi / mood)
  - nilai
kategori (makanan / obat / hiburan / dll)
```

Harga tidak lagi hardcode seperti di `ShopManager.cs:20-23`.

### 5.2 Inventory & keranjang
```text
InventoryItem { itemId, jumlah }
CartItem     { itemId, jumlah }
```

### 5.3 Perpanjangan `GameSaveState`
Field yang perlu ditambah:

```text
familyStatus[]   // state 4 anggota
homeInventory[]  // barang di rumah
shopStock[]      // stok tiap item di toko
```

Field existing: `currentDay`, `playerCash`, tiket, `penalty`, `trust`.

### 5.4 Titik simpan
Saat ini save hanya di akhir shift dan akhir belanja tiket (`TASK-0005`). Untuk fitur ini perlu diputuskan titik simpan tambahan, misalnya:
- setelah checkout
- setelah memberi barang ke keluarga
- saat keluar rumah menuju toko

---

## 6. Existing code yang relevan

| Kode | Status |
|---|---|
| `Schema.cs:318-334` `FamilyMood` / `FamilyMemberStatus` | Ada, belum dipakai |
| `GameSaveState.cs:7-18` | Belum punya family/inventory/stok |
| `ShopManager.cs:7` | Prototype; hanya di scene `Ptorotype`, tidak di build; harga hardcode; `DrawCheckbox()` masih `Instantiate` |
| `ToggleBarScriptItemBuy.cs` | Helper UI, belum dipakai |
| `Docs/FEATURE_LIST.md:26` | Shop/kebutuhan masih **Partial** |

---

## 7. Constraint (aturan project)

- **Jangan buat objek saat runtime** (`Instantiate`, `new GameObject`, `AddComponent`); semua objek disiapkan di Editor.
- Hanya edit scene ber-prefix `_agent` dan script/asset baru.
- Prefab lama tidak diedit langsung.
- Event static wajib subscribe/unsubscribe di `OnEnable`/`OnDisable`.
- Material outline disiapkan sebagai asset/material di Editor.
- Save path tetap `Application.persistentDataPath/game_save.json`.

---

## 8. Open questions

1. Jumlah final anggota keluarga: 3 (Nasya/Virly/Kraisa) atau 4 termasuk Aldo?
2. Stok toko di-reset tiap hari atau permanen?
3. Aturan efek barang: 1 item selalu menaikkan mood, atau tergantung karakter?
4. Apakah `ShopManager` lama dihapus/diganti, atau dipertahankan untuk tiket evakuasi?
5. Tombol Give harus memilih barang dari inventory dulu, atau langsung memberi item pertama yang cocok?

---

## 9. Acceptance criteria (awal)

- [ ] `Home_agent.unity` dan `Shop_agent.unity` dibuat.
- [ ] Hover karakter menampilkan seluruh `FamilyMemberStatus`.
- [ ] Klik karakter → dialog → tombol Give / Leave berfungsi.
- [ ] Pintu memunculi popup konfirmasi "Pergi Berbelanja?".
- [ ] Barang 3D punya outline putih tebal saat hover.
- [ ] Popup barang menampilkan nama, harga, stok, deskripsi.
- [ ] Tidak bisa membeli jika stok 0 atau melebihi stok.
- [ ] Keranjang bisa ubah jumlah & hapus item.
- [ ] Kasir memotong uang, mengurangi stok, mengisi inventory.
- [ ] Inventory, family status, dan stok tersimpan di save.
- [ ] Kembali ke rumah dan bisa memberi barang ke keluarga.
- [ ] Tidak ada runtime object creation baru.
