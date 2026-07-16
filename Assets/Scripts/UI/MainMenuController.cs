using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Tooltip("Nama scene awal untuk New Game (contoh: Prologue)")]
    public string newGameScene = "Prologue";

    [Header("Panels")]
    [Tooltip("Panel System / Settings yang ingin ditampilkan saat mengklik Settings. Di-assign otomatis jika kosong.")]
    public GameObject systemPanel;

    private void Start()
    {
        // 1. Cari SystemPanel secara dinamis di bawah Canvas (mendukung kondisi panel nonaktif)
        if (systemPanel == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null) canvas = FindFirstObjectByType<Canvas>();

            if (canvas != null)
            {
                Transform panelTransform = FindDeepChild(canvas.transform, "SystemPanel");
                if (panelTransform != null)
                {
                    systemPanel = panelTransform.gameObject;
                }
            }
        }

        // 2. Cari SettingsButton secara dinamis dan hubungkan klik event-nya
        Canvas rootCanvas = GetComponentInParent<Canvas>();
        if (rootCanvas == null) rootCanvas = FindFirstObjectByType<Canvas>();

        if (rootCanvas != null)
        {
            Transform btnTransform = FindDeepChild(rootCanvas.transform, "SettingsButton");
            if (btnTransform != null)
            {
                UnityEngine.UI.Button settingsBtn = btnTransform.GetComponent<UnityEngine.UI.Button>();
                if (settingsBtn != null)
                {
                    settingsBtn.onClick.RemoveListener(OpenSettings);
                    settingsBtn.onClick.AddListener(OpenSettings);
                    Debug.Log("[MainMenuController] Sukses menghubungkan SettingsButton ke OpenSettings secara otomatis.");
                }
            }
        }
    }

    // Helper pencarian objek anak secara rekursif (mendukung objek inactive)
    private Transform FindDeepChild(Transform parent, string targetName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == targetName)
                return child;
            Transform result = FindDeepChild(child, targetName);
            if (result != null)
                return result;
        }
        return null;
    }

    // Dipanggil oleh tombol Start / New Game
    public void StartNewGame()
    {
        Debug.Log("Memulai permainan baru...");
        
        // Reset FlagManager & InventoryManager ke kondisi awal (kosong) jika ada
        if (FlagManager.instance != null)
        {
            FlagManager.instance.SetFlags(new System.Collections.Generic.List<string>());
        }
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.LoadInventory(new System.Collections.Generic.List<SavedItem>(), 300);
        }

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

    // Dipanggil saat klik tombol Settings
    public void OpenSettings()
    {
        if (systemPanel != null)
        {
            systemPanel.SetActive(true);

            // Muat ulang data settings tersimpan agar tampilan slider/dropdown sinkron
            SystemSettingsManager settingsManager = systemPanel.GetComponent<SystemSettingsManager>();
            if (settingsManager != null)
            {
                settingsManager.LoadSettings();
            }
        }
        else
        {
            Debug.LogError("Gagal membuka settings: SystemPanel belum di-assign dan tidak ditemukan di Canvas!");
        }
    }

    // Dipanggil oleh tombol Quit
    public void QuitGame()
    {
        Debug.Log("Keluar dari game...");
        Application.Quit();
    }
}
