# Skill System Documentation

Dokumentasi ini menjelaskan sistem pengelolaan skill pemain pada game **Revenant**, meliputi logika Unlock, Equip/Unequip, representasi visual, dan integrasi data character level.

---

## 1. Komponen Utama Sistem Skill

*   **SkillManager (Singleton)**: Penyimpan data global untuk semua skill di dalam scene. Mengelola daftar skill (`skills`), batasan slot terpasang (`MAX_EQUIPPED_SKILLS = 3`), serta fitur testing mode.
*   **SkillData (ScriptableObject)**: Berisi data statis skill (nama, ikon, deskripsi, damage dasar, biaya mana, cooldown, tipe skill, dan level minimum yang dibutuhkan). Aset baru dapat dibuat via `Create -> Game -> Skill`.
*   **SkillSlotUi (MonoBehaviour)**: Komponen visual slot skill individual di dalam grid UI yang bertugas merender ikon, border, dan tombol status (lock/unlock/equip).
*   **UnlockModalUI (MonoBehaviour)**: Modal popup popup dinamis untuk konfirmasi tindakan unlock, equip, dan unequip skill.

---

## 2. Fitur Testing Tanpa Player Stats (`testPlayerLevel`)

Karena sistem player stats (level karakter asli) sedang dikembangkan di branch lain oleh programmer karakter, `SkillManager` menyediakan **Testing Helper** untuk mempermudah pengerjaan UI:

*   **`testPlayerLevel`**: Variabel integer di `SkillManager`. Jika di-set `>= 0` (misalnya level 15), sistem UI skill akan membaca nilai ini sebagai level karakter, mengabaikan level asli dari script `PlayerSetup`.
*   **Context Menu**: Dapat diakses dengan klik kanan komponen `SkillManager` di Unity Inspector:
    *   `Set Test Player Level to 15` (Mengeset level ke 15 secara instan untuk simulasi unlock).
    *   `Clear Test Player Level` (Mereset level testing ke `-1` untuk kembali menggunakan level asli).

---

## 3. Logika Aksi di `UnlockModalUI.cs`

Aksi unlock/equip dikendalikan secara terpusat oleh fungsi `UnlockSkill()`:

### A. Unlock Skill (Membuka Kunci)
*   **Syarat**: Status skill saat ini harus belum terbuka (`isUnlocked = false`) dan level karakter (dari stats asli atau level uji `testPlayerLevel`) harus `>= requiredLevel` dari skill tersebut.
*   **Hasil**: Mengeset `isUnlocked = true` dan `state = Unlocked`. Data disinkronkan ke stats di script `PlayerSetup.stats.unlockedSkills` (jika objek PlayerSetup ada di scene).

### B. Equip Skill (Memasang Skill ke Shortcut)
*   **Syarat**: Skill harus sudah di-unlock terlebih dahulu.
*   **Batasan**: Jumlah skill yang aktif terpasang dibatasi oleh **maksimal 3 slot** (`SkillManager.MAX_EQUIPPED_SKILLS`).
*   **Hasil**: Jika slot masih tersedia, mengeset `isEquipped = true` dan `state = Equipped`. Jika sudah terpasang 3 skill, tombol Equip akan dinonaktifkan di UI dan menampilkan teks `"Max Equipped (3/3)"`.

### C. Unequip Skill (Melepas Pemasangan Skill)
*   **Syarat**: Status skill saat ini sedang terpasang (`isEquipped = true`).
*   **Hasil**: Mengubah status menjadi `isEquipped = false` dan `state = Unlocked` sehingga slot kosong dapat dipakai untuk skill lainnya.

---

## 4. Representasi Visual Status Skill (`SkillSlotUi.cs`)

Setiap slot merefleksikan 3 status visual yang berbeda:

| Status Skill | Warna Ikon Skill | Warna & Opacity Border | Ikon Indikator (`stateIcon`) |
|---|---|---|---|
| **Locked** (Terkunci) | Redup (`alpha = 0.35`) | Putih Redup (`alpha = 0.3`) | Logo Gembok (`lockIcon`) |
| **Unlocked** (Terbuka/Unequipped) | Cerah (`alpha = 1.0`) | Putih Redup (`alpha = 0.3`) | Logo Centang (`unlockIcon`) |
| **Equipped** (Sedang Digunakan) | Cerah (`alpha = 1.0`) | **Hijau Terang** (`alpha = 1.0`) | Logo Pedang (`equippedIcon`) |

---

## 5. Alur Navigasi Klik Mouse

*   **Klik Kiri**: Menyeleksi slot skill (`SelectSlot`) dan menampilkan detail informasi skill di panel deskripsi (`SkillDetailUI`). Klik kiri **tidak** membuka modal popup demi kenyamanan navigasi.
*   **Klik Kanan**: Membuka popup konfirmasi `UnlockModalUI` di dekat posisi kursor mouse untuk melakukan aksi Unlock, Equip, atau Unequip.

---

## 6. Cara Menambahkan Skill Baru ke Game

1. Klik kanan di folder project Unity → `Create -> Game -> Skill`.
2. Beri nama file asset (misal: `Fireball.asset`).
3. Konfigurasi data di Inspector:
    *   **Skill Name**: `Fireball`
    *   **Icon**: Masukkan sprite ikon skill.
    *   **Required Level**: Level minimum untuk unlock (misal: 5).
    *   **Base Damage**, **Mana Cost**, dan **Cooldown**.
4. Tarik asset tersebut masukkan ke dalam list **`skills`** pada komponen **`SkillManager`** yang ada di scene Unity.
5. Jalankan game, skill baru akan otomatis ter-render pada grid UI.
