using UnityEngine;
using UnityEngine.SceneManagement;

public class CoreGameDDOL : MonoBehaviour
{
    public static CoreGameDDOL instance;

    [Header("UI Canvas")]
    [Tooltip("Canvas game global yang berisi HUD player. Jika kosong, akan otomatis mencari child bernama 'GlobalCanvas'.")]
    public GameObject globalCanvas;

    private void Awake()
    {
        // Sistem Singleton untuk menjaga agar hanya ada SATU CoreGameDDOL di seluruh game
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Melindungi objek ini dan semua child-nya dari kehancuran

            // Otomatis cari child GlobalCanvas jika belum di-assign
            if (globalCanvas == null)
            {
                Transform canvasTransform = transform.Find("GlobalCanvas");
                if (canvasTransform != null)
                {
                    globalCanvas = canvasTransform.gameObject;
                }
            }

            // Proaktif mendaftarkan instance UI Manager yang berada di child tidak aktif (seperti MerchantShopPanel)
            MerchantShopUI shopUI = GetComponentInChildren<MerchantShopUI>(true);
            if (shopUI != null && MerchantShopUI.Instance == null)
            {
                MerchantShopUI.Instance = shopUI;
                Debug.Log("[CoreGameDDOL] Berhasil mendaftarkan MerchantShopUI.Instance secara proaktif dari child inactive.");
            }

            // Jalankan pengecekan visibilitas canvas saat startup
            UpdateCanvasVisibility(SceneManager.GetActiveScene().name);
        }
        else
        {
            Destroy(gameObject); // Jika sudah ada, hancurkan yang baru (kloningan)
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateCanvasVisibility(scene.name);
        
        if (UIReferences.instance != null && UIReferences.instance.loadingPanel != null)
        {
            UIReferences.instance.loadingPanel.SetActive(false);
        }
    }

    private void UpdateCanvasVisibility(string sceneName)
    {
        if (globalCanvas != null)
        {
            // Sembunyikan Canvas HUD di HomeScreen, SplashScreen, Prologue, dan Ending
            bool isMenuScene = (sceneName == "HomeScreen" || sceneName == "SplashScreen" || sceneName == "Splash" || sceneName == "Prologue" || sceneName == "Ending");
            globalCanvas.SetActive(!isMenuScene);
            Debug.Log($"[CoreGameDDOL] Scene: {sceneName} | Mengatur status aktif GlobalCanvas ke: {!isMenuScene}");
            
            // Hapus Player dan Ally yang terbawa (DDOL) jika masuk ke scene menu
            if (isMenuScene)
            {
                DestroyGameplayObjects();
                if (MusicManager.Instance != null)
                {
                    MusicManager.Instance.StopMusic();
                }
            }
        }
    }

    private void DestroyGameplayObjects()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Destroy(player);
        }

        GameObject[] allies = GameObject.FindGameObjectsWithTag("Ally");
        foreach (GameObject ally in allies)
        {
            Destroy(ally);
        }

        // Bersihkan dictionary Ally agar bisa di-spawn ulang tanpa masalah
        AllyAI.activeCompanions.Clear();
    }
}
