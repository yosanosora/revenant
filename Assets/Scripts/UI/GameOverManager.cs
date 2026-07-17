using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [Header("UI Panels")]
    [Tooltip("Panel Game Over (berisi teks Game Over dan tombol-tombol)")]
    public GameObject gameOverPanel;
    [Tooltip("CanvasGroup dari Panel Game Over untuk efek fade-in tulisan/tombol")]
    public CanvasGroup gameOverCanvasGroup;

    [Header("Transition Durations")]
    public float delayBeforeFade = 1.0f;
    public float blackFadeDuration = 1.5f;
    public float uiFadeDuration = 1.0f;

    private Coroutine flowCoroutine;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            if (gameOverPanel != null && gameOverCanvasGroup == null)
            {
                gameOverCanvasGroup = gameOverPanel.GetComponent<CanvasGroup>();
                if (gameOverCanvasGroup == null)
                    gameOverCanvasGroup = gameOverPanel.AddComponent<CanvasGroup>();
            }

            if (gameOverCanvasGroup != null)
            {
                gameOverCanvasGroup.alpha = 0f;
                gameOverCanvasGroup.interactable = false;
                gameOverCanvasGroup.blocksRaycasts = false;
            }
        }
        else
        {
            Destroy(gameObject);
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
        if (flowCoroutine != null)
        {
            StopCoroutine(flowCoroutine);
            flowCoroutine = null;
        }

        if (fadeCoroutine != null)
        {
            if (gameObject.activeInHierarchy) StopCoroutine(fadeCoroutine);
            else if (CoreGameDDOL.instance != null) CoreGameDDOL.instance.StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        // Jika kita masuk ke scene tanpa Loading/Fade, pastikan alpha dipaksa ke 0 agar tidak nyangkut
        if (UIReferences.instance != null && UIReferences.instance.fadePanel != null)
        {
            CanvasGroup fadeCG = UIReferences.instance.fadePanel.GetComponent<CanvasGroup>();
            if (fadeCG != null && fadeCG.alpha > 0f)
            {
                // Biarkan coroutine perlahan mengubahnya ke 0
            }
        }

        if (gameOverPanel != null && gameOverCanvasGroup == null)
        {
            gameOverCanvasGroup = gameOverPanel.GetComponent<CanvasGroup>();
            if (gameOverCanvasGroup == null)
                gameOverCanvasGroup = gameOverPanel.AddComponent<CanvasGroup>();
        }

        if (gameOverCanvasGroup != null)
        {
            gameOverCanvasGroup.alpha = 0f;
            gameOverCanvasGroup.interactable = false;
            gameOverCanvasGroup.blocksRaycasts = false;
        }

        // Hidupkan kembali Player dan Ally jika mereka mati agar tidak terbaring/tidur saat restart
        // Menggunakan PlayerSetup.instance (Singleton) untuk memastikan kita menghidupkan kembali player yang persistent, bukan duplikat sementara yang akan di-destroy
        if (PlayerSetup.instance != null)
        {
            HealthSystem pHealth = PlayerSetup.instance.GetComponent<HealthSystem>();
            if (pHealth != null)
            {
                pHealth.Revive(1.0f); // Pulihkan darah penuh
            }
        }
        else
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                HealthSystem pHealth = player.GetComponent<HealthSystem>();
                if (pHealth != null)
                {
                    pHealth.Revive(1.0f);
                }
            }
        }

        GameObject ally = GameObject.FindGameObjectWithTag("Ally");
        if (ally != null)
        {
            HealthSystem aHealth = ally.GetComponent<HealthSystem>();
            if (aHealth != null)
            {
                aHealth.Revive(1.0f); // Pulihkan darah penuh ally
            }
        }

        // Fade out layar hitam agar game kembali terlihat secara perlahan
        if (gameObject.activeInHierarchy)
        {
            fadeCoroutine = StartCoroutine(FadeScreenIn());
        }
        else if (CoreGameDDOL.instance != null)
        {
            fadeCoroutine = CoreGameDDOL.instance.StartCoroutine(FadeScreenIn());
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F4))
        {
            Debug.Log("[GameOverManager] F4 key pressed! Debug-triggering Game Over...");
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        if (flowCoroutine != null)
        {
            StopCoroutine(flowCoroutine);
        }
        flowCoroutine = StartCoroutine(GameOverFlow());
    }

    private IEnumerator GameOverFlow()
    {
        // 1. Hentikan musik latar belakang (BGM) agar musik Game Over terdengar jelas
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.StopMusic();
        }

        // Tunggu sebentar menggunakan waktu nyata (Realtime) agar animasi mati karakter utama mulai berjalan
        yield return new WaitForSecondsRealtime(delayBeforeFade);

        // 2. Fade layar menjadi hitam secara perlahan (menggunakan unscaledDeltaTime)
        if (UIReferences.instance != null && UIReferences.instance.fadePanel != null)
        {
            GameObject fadePanel = UIReferences.instance.fadePanel;
            CanvasGroup fadeCG = fadePanel.GetComponent<CanvasGroup>();
            if (fadeCG == null)
            {
                fadeCG = fadePanel.AddComponent<CanvasGroup>();
            }

            float elapsed = 0f;
            float startAlpha = fadeCG.alpha;

            while (elapsed < blackFadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeCG.alpha = Mathf.Lerp(startAlpha, 1f, elapsed / blackFadeDuration);
                yield return null;
            }
            fadeCG.alpha = 1f;
        }

        // --- PAUSE GAME SECARA TOTAL DI SINI ---
        Time.timeScale = 0f;

        // Hentikan suara sisa tebasan/serangan pertempuran sebelumnya
        if (SFXManager.instance != null && SFXManager.instance.sfxSource != null)
        {
            SFXManager.instance.sfxSource.Stop();
        }

        // 2.5 Mainkan lagu/SFX Game Over yang sudah dimasukkan ke SFXManager
        if (SFXManager.instance != null)
        {
            SFXManager.instance.PlaySFX("game_over");
        }

        // 3. Tampilkan Panel Game Over dan fade-in tulisannya
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            gameOverPanel.transform.SetAsLastSibling();
            LogUIHierarchy();
        }

        if (gameOverCanvasGroup != null)
        {
            // Aktifkan interaksi tombol
            gameOverCanvasGroup.interactable = true;
            gameOverCanvasGroup.blocksRaycasts = true;

            float elapsed = 0f;
            while (elapsed < uiFadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                gameOverCanvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / uiFadeDuration);
                yield return null;
            }
            gameOverCanvasGroup.alpha = 1f;
        }
    }

    private void LogUIHierarchy()
    {
        Debug.Log("[GameOverManager] Diagnostic Log:");
        if (gameOverPanel == null)
        {
            Debug.LogError("[GameOverManager] gameOverPanel is NULL!");
            return;
        }

        Debug.Log($"[GameOverManager] Panel Active: {gameOverPanel.activeSelf} | ActiveInHierarchy: {gameOverPanel.activeInHierarchy}");
        CanvasGroup cg = gameOverPanel.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            Debug.Log($"[GameOverManager] Panel CanvasGroup: alpha={cg.alpha}, interactable={cg.interactable}, blocksRaycasts={cg.blocksRaycasts}");
        }

        // Cari ButtonContainer
        Transform container = gameOverPanel.transform.Find("ButtonContainer");
        if (container == null)
        {
            container = gameOverPanel.GetComponentInChildren<UnityEngine.UI.HorizontalLayoutGroup>()?.transform;
        }

        if (container != null)
        {
            Debug.Log($"[GameOverManager] ButtonContainer found: {container.name} | Active: {container.gameObject.activeSelf} | ActiveInHierarchy: {container.gameObject.activeInHierarchy}");
            RectTransform rect = container.GetComponent<RectTransform>();
            if (rect != null)
            {
                Debug.Log($"[GameOverManager] ButtonContainer RectTransform: anchoredPosition={rect.anchoredPosition}, sizeDelta={rect.sizeDelta}, scale={rect.localScale}");
            }

            // Loop children (buttons)
            for (int i = 0; i < container.childCount; i++)
            {
                Transform child = container.GetChild(i);
                Debug.Log($"[GameOverManager] Child {i}: {child.name} | Active: {child.gameObject.activeSelf} | ActiveInHierarchy: {child.gameObject.activeInHierarchy} | Scale: {child.localScale}");
                RectTransform childRect = child.GetComponent<RectTransform>();
                if (childRect != null)
                {
                    Debug.Log($"[GameOverManager] Child {i} RectTransform: anchoredPosition={childRect.anchoredPosition}, sizeDelta={childRect.sizeDelta}, scale={childRect.localScale}");
                }
                
                TMP_Text txt = child.GetComponentInChildren<TMP_Text>();
                if (txt != null)
                {
                    Debug.Log($"[GameOverManager] Child {i} Text: '{txt.text}' | Active: {txt.gameObject.activeInHierarchy} | Color: {txt.color}");
                }
                else
                {
                    Debug.LogWarning($"[GameOverManager] Child {i} does not have TMP_Text!");
                }
            }
        }
        else
        {
            Debug.LogError("[GameOverManager] ButtonContainer NOT found under gameOverPanel!");
        }
    }

    private IEnumerator FadeScreenIn()
    {
        if (UIReferences.instance != null && UIReferences.instance.fadePanel != null)
        {
            GameObject fadePanel = UIReferences.instance.fadePanel;
            CanvasGroup fadeCG = fadePanel.GetComponent<CanvasGroup>();
            if (fadeCG == null)
            {
                fadeCG = fadePanel.AddComponent<CanvasGroup>();
            }

            float elapsed = 0f;
            float startAlpha = fadeCG.alpha;

            while (elapsed < 1.0f) // Durasi fade-in dari hitam ke gameplay terang
            {
                elapsed += Time.unscaledDeltaTime;
                fadeCG.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / 1.0f);
                yield return null;
            }
            fadeCG.alpha = 0f;
        }
    }

    #region Button Events

    public void RestartGame()
    {
        Debug.Log("[GameOverManager] Restarting level...");
        Time.timeScale = 1f;
        
        // Memuat ulang scene yang sedang aktif saat ini
        string activeScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(activeScene);
    }

    public void BackToMenu()
    {
        Debug.Log("[GameOverManager] Returning to HomeScreen...");
        Time.timeScale = 1f;
        SceneManager.LoadScene("HomeScreen");
    }

    #endregion
}
