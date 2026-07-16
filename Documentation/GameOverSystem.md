# Game Over & UI Interaction Documentation

Dokumentasi ini menjelaskan cara kerja sistem Game Over sinematik, efek interaksi tombol (hover), serta panduan bagi programmer Save/Load untuk mengintegrasikan lokasi koordinat simpanan terakhir ke tombol **Restart**.

---

## 1. Alur Kerja Game Over (Game Over Flow)

Ketika darah Player mencapai `0` (mati), rangkaian aksi berikut akan dijalankan secara otomatis:

```mermaid
graph TD
    A[Player HP = 0] --> B[PlayerController & Combat dinonaktifkan]
    B --> C[BGM Dihentikan lewat MusicManager]
    C --> D[Layar memudar ke hitam selama 1.5 detik]
    D --> E[Game di-pause total timescale = 0]
    E --> F[Semua SFX pertempuran dihentikan]
    F --> G[SFX game_over diputar lewat SFXManager]
    G --> H[Panel Game Over muncul & memudar masuk selama 1.0 detik]
```

*   **Pencegahan Bug / Keadaan Mati**: Ketika scene dimuat ulang setelah restart, script secara otomatis mendeteksi jika Player/Ally masih dalam status mati. Sistem akan langsung memulihkan HP mereka menjadi 100%, menghidupkan kembali kontrol pergerakan, dan mereset animasi mereka kembali ke status berdiri (`Idle`).

---

## 2. Panduan Integrasi untuk Programmer Save/Load (Restart ke Koordinat Terakhir)

Secara default, tombol **Restart** diatur untuk memuat ulang scene aktif saat ini:

```csharp
public void RestartGame()
{
    Time.timeScale = 1f;
    string activeScene = SceneManager.GetActiveScene().name;
    SceneManager.LoadScene(activeScene);
}
```

### Cara Menghubungkan ke Sistem Save & Load Koordinat:

Jika rekan Anda sudah membuat script/logic Save/Load (misalnya bernama `SaveLoadManager.cs`), mereka dapat dengan mudah mengubah method `RestartGame()` di dalam script **`GameOverManager.cs`** agar memuat file simpanan alih-alih hanya mereload scene biasa.

#### Opsi A: Memanggil Fungsi Load Milik Rekan Anda
Ganti isi method `RestartGame()` di [GameOverManager.cs](file:///d:/Unity/Revenant/Assets/Scripts/UI/GameOverManager.cs) menjadi:

```csharp
public void RestartGame()
{
    Debug.Log("[GameOverManager] Restarting game from saved coordinate...");
    Time.timeScale = 1f; // Pastikan waktu berjalan kembali

    // Panggil script Save/Load milik rekan Anda
    if (SaveLoadManager.Instance != null)
    {
        SaveLoadManager.Instance.LoadGame(); 
        // LoadGame() idealnya memuat scene tersimpan & mengatur posisi Player.transform.position ke koordinat tersimpan.
    }
    else
    {
        // Fallback jika manager tidak ditemukan
        string activeScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(activeScene);
    }
}
```

#### Opsi B: Memuat Koordinat Player Secara Langsung
Jika data koordinat disimpan di variabel global (seperti `GameData` atau `PlayerPrefs`), rekan Anda dapat menyetel posisi koordinat setelah scene dimuat ulang di dalam callback `OnSceneLoaded` pada `GameOverManager.cs`:

```csharp
private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
{
    // ... (kode pemulihan HP & animasi yang sudah ada)

    // Contoh memuat koordinat dari PlayerPrefs:
    if (player != null && PlayerPrefs.HasKey("Player_Save_X"))
    {
        float x = PlayerPrefs.GetFloat("Player_Save_X");
        float y = PlayerPrefs.GetFloat("Player_Save_Y");
        player.transform.position = new Vector3(x, y, player.transform.position.z);
    }
}
```

---

## 3. Komponen Efek Hover Tombol (`UIButtonHover.cs`)

Untuk memberikan umpan balik visual yang premium, kita menggunakan komponen **`UIButtonHover.cs`** pada tombol-tombol UI.

### Fitur Utama:
*   **Scale Up / Down**: Membesarkan tombol secara halus sebesar 8% (`1.08x`) saat kursor berada di atas tombol, dan mengecilkannya kembali saat kursor keluar.
*   **Aman saat Pause**: Animasi pembesaran menggunakan `Time.unscaledDeltaTime` sehingga **tetap berjalan mulus meskipun game sedang di-pause (`Time.timeScale = 0`)** pada layar Game Over.
*   **Integrasi SFX**: Mendukung pemutaran efek suara klik/hover secara otomatis melalui parameter `hoverSFXName` yang terhubung ke `SFXManager`.

### Cara Penggunaan di Unity Editor:
1. Pilih GameObject tombol yang ingin diberi efek hover (misal: tombol **Restart** atau **Back to Menu**).
2. Tambahkan script **`UIButtonHover`** (Add Component -> UIButtonHover).
3. (Opsional) Di panel Inspector, isi kolom **`Hover SFX Name`** dengan nama efek suara yang ada di `SFXManager` jika ingin memutar suara saat tombol disentuh kursor.
