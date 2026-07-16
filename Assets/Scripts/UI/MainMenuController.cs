using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Tooltip("Nama scene awal untuk New Game (contoh: Prologue)")]
    public string newGameScene = "Prologue";

    // Dipanggil oleh tombol Start / New Game
    public void StartNewGame()
    {
        Debug.Log("Memulai permainan baru...");
        // Opsional: Jika kamu punya sistem untuk mereset data lama sebelum mulai game baru, panggil di sini.
        // Contoh: FlagManager.instance.ResetAllFlags(); atau InventoryManager.Instance.ClearInventory();

        // Pindah ke scene awal
        SceneManager.LoadScene(newGameScene);
    }

    // Dipanggil oleh tombol Load Game
    public void LoadSavedGame()
    {
        if (SaveManager.Instance != null)
        {
            Debug.Log("Mencoba memuat data save terakhir...");
            SaveManager.Instance.LoadGame();
        }
        else
        {
            Debug.LogError("SaveManager tidak ditemukan! Pastikan prefab GameCore DDOL sudah ada di scene.");
        }
    }

    // Dipanggil oleh tombol Quit
    public void QuitGame()
    {
        Debug.Log("Keluar dari game...");
        Application.Quit();
    }
}
