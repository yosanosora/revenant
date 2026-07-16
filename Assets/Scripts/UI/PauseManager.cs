using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    private bool isPaused;

    private void Start()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        ResumeGame();
    }

    private void Update()
    {
        // Dapatkan nama scene aktif saat ini
        string activeSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        // Batasi agar tidak bisa pause jika berada di HomeScreen (Main Menu) atau SplashScreen
        if (activeSceneName == "HomeScreen" || activeSceneName == "SplashScreen" || activeSceneName == "Splash")
        {
            return;
        }

        // Batasi juga jika objek Player tidak ditemukan di scene (bukan area gameplay)
        if (GameObject.FindGameObjectWithTag("Player") == null)
        {
            return;
        }

        // Batasi jika player sedang mati (HP <= 0) agar tidak bisa pause ketika layar Game Over tampil
        if (PlayerSetup.instance != null)
        {
            HealthSystem pHealth = PlayerSetup.instance.GetComponent<HealthSystem>();
            if (pHealth != null && pHealth.currentHP <= 0)
            {
                return;
            }
        }

        // Batasi jika Merchant Shop sedang terbuka (karena toko menggunakan ESC untuk menutup dirinya sendiri)
        if (MerchantShopUI.Instance != null && MerchantShopUI.Instance.shopPanel != null && MerchantShopUI.Instance.shopPanel.activeSelf)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ResumeGame()
    {
        isPaused = false;

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}