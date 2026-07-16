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
    }

    private void UpdateCanvasVisibility(string sceneName)
    {
        if (globalCanvas != null)
        {
            // Sembunyikan Canvas HUD di HomeScreen dan SplashScreen
            bool isMenuScene = (sceneName == "HomeScreen" || sceneName == "SplashScreen" || sceneName == "Splash");
            globalCanvas.SetActive(!isMenuScene);
            Debug.Log($"[CoreGameDDOL] Scene: {sceneName} | Mengatur status aktif GlobalCanvas ke: {!isMenuScene}");
        }
    }
}
