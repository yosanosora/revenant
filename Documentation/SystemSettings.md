# System Settings Documentation

Dokumentasi ini menjelaskan arsitektur dan cara kerja sistem pengaturan game (**System Settings**) pada game **Revenant**, meliputi pengelolaan volume audio (Master, Music, SFX, UI), setelan grafis (Fullscreen, VSync), serta manajemen performa (Target FPS).

---

## 1. Arsitektur Utama

Sistem pengaturan dikendalikan oleh komponen **`SystemSettingsManager.cs`** yang terpasang pada canvas UI Menu Pengaturan.
*   **Auto-Save**: Pengaturan disimpan secara otomatis menggunakan `PlayerPrefs` bawaan Unity setiap kali pemain mengubah nilai UI (Slider/Dropdown/Toggle). Game tidak memerlukan tombol "Save" manual.
*   **Pemisahan Aksi (`Set` vs `Apply`)**:
    *   Fungsi **`Set...`** dipanggil oleh *UI Listener* (ketika slider digeser/dropdown dipilih). Fungsi ini akan menerapkan visual sementara dan menulis data ke `PlayerPrefs` secara instan.
    *   Fungsi **`Apply...`** dipanggil secara internal (oleh sistem load di awal game) untuk menerapkan setelan ke Unity Engine tanpa menyimpan ulang ke `PlayerPrefs` (mencegah loop rekursif).

---

## 2. Sistem Audio (Sound Separation)

Volume game dibagi secara independen ke dalam 4 kategori dengan sistem kontrol ganda:

### A. Penggunaan AudioMixer (Direkomendasikan)
Jika variabel `audioMixer` dihubungkan di Inspector, volume akan dikontrol menggunakan desibel logaritmik (skala profesional `-80dB` s.d. `0dB`) dengan memanggil:
`audioMixer.SetFloat(ParameterName, Mathf.Log10(value) * 20f);`

*Pastikan parameter mixer di Unity ter-expose dengan nama berikut:*
*   **MasterVolume** (Volume Keseluruhan)
*   **MusicVolume** (BGM)
*   **SFXVolume** (Efek Suara Karakter & Monster)
*   **UIVolume** (Suara Tombol & Klik Dialog Teks)

### B. Fallback AudioSource (Cadangan)
Jika `audioMixer` dikosongkan, script otomatis beralih menggunakan referensi manual ke `AudioSource`:
*   `musicSource` untuk BGM.
*   `sfxSources` (List) untuk melacak volume efek suara gameplay.
*   `uiSources` (List) untuk melacak volume suara interaksi UI.

---

## 3. Pengaturan Layar & Konfirmasi Layar Aman

### A. Fullscreen Mode
*   Menggunakan dropdown dengan opsi **Windowed** (Indeks 0) dan **Fullscreen** (Indeks 1).
*   **Confirmation Modal (Revert / Timeout 10 Detik)**:
    *   Ketika mode layar diubah, game akan menerapkan mode baru sementara, lalu menampilkan jendela modal konfirmasi dengan hitung mundur 10 detik.
    *   Jika pemain menekan **Accept** (`AcceptChanges()`), setelan baru akan disimpan permanen ke `PlayerPrefs`.
    *   Jika pemain mendiamkan game (tidak merespon dalam 10 detik) atau menekan **Cancel** (`RevertChanges()`), game akan mengembalikan setelan layar ke mode sebelumnya demi keamanan jika monitor pemain tidak mendukung.

### B. VSync (Vertical Sync)
*   Mengontrol sinkronisasi frame rate dengan refresh rate monitor pemain (`QualitySettings.vSyncCount`).
*   Disimpan di PlayerPrefs dengan key `VSync` (`1` untuk aktif, `0` untuk nonaktif).

---

## 4. Manajemen Performa (Target FPS)

Untuk mengoptimalkan beban GPU/baterai, ditambahkan dropdown FPS dengan opsi pemetaan:

| Opsi UI | Nilai TargetFrameRate Unity (`Application.targetFrameRate`) |
|---|---|
| **30 FPS** | `30` |
| **45 FPS** | `45` |
| **60 FPS** | `60` |
| **Unlimited** | `-1` (Mengikuti FPS maksimal sistem) |

*Catatan: Target FPS hanya bekerja secara efektif jika VSync dinonaktifkan.*

---

## 5. PlayerPrefs Keys Reference (Penyimpanan)

Semua pengaturan di-save ke registry game melalui registry key berikut:

| Nama Pengaturan | Tipe Data | PlayerPrefs Key | Nilai Default |
|---|---|---|---|
| Master Volume | `float` | `MasterVolume` | `1.0f` |
| Music Volume | `float` | `MusicVolume` | `1.0f` |
| SFX Volume | `float` | `SFXVolume` | `1.0f` |
| UI Volume | `float` | `UIVolume` | `1.0f` |
| Fullscreen Mode | `int` | `Fullscreen` | `Screen.fullScreen ? 1 : 0` |
| Target FPS Index | `int` | `TargetFPS` | `2` (60 FPS) |
| VSync State | `int` | `VSync` | `1` (Aktif) |
