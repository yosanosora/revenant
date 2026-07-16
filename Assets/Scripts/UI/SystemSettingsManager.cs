using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Audio;

public class SystemSettingsManager : MonoBehaviour
{
    [Header("Audio UI Elements")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Slider uiVolumeSlider;

    [Header("Audio Mixer (Recommended)")]
    [Tooltip("Hubungkan AudioMixer kamu di sini. Pastikan parameter eksposurnya diberi nama: MasterVolume, MusicVolume, SFXVolume, UIVolume")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Audio Sources (Fallback if no Mixer)")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private List<AudioSource> sfxSources = new List<AudioSource>();
    [SerializeField] private List<AudioSource> uiSources = new List<AudioSource>();

    [Header("Display")]
    [SerializeField] private TMP_Dropdown fullscreenDropdown;
    [SerializeField] private TMP_Dropdown fpsDropdown;
    [SerializeField] private Toggle vsyncToggle;

    [Header("Confirmation")]
    [SerializeField] private GameObject confirmationModal;
    [SerializeField] private TMP_Text countdownText;
    private UnityEngine.UI.Text countdownLegacyText;

    // PlayerPrefs Keys
    private const string MASTER_KEY = "MasterVolume";
    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";
    private const string UI_KEY = "UIVolume";
    private const string FULLSCREEN_KEY = "Fullscreen";
    private const string VSYNC_KEY = "VSync";
    private const string FPS_KEY = "TargetFPS";

    // Variabel state untuk fullscreen
    private int currentFullscreenIndex;
    private int pendingFullscreenIndex;

    private Coroutine countdownCoroutine;
    private const float COUNTDOWN_TIME = 10f;

    private void Start()
    {
        // Hubungkan semua komponen UI secara otomatis berdasarkan nama hirarki jika belum di-assign di Inspector
        AutoAssignUIElements();

        if (fullscreenDropdown != null) SetupFullscreenDropdown();
        if (fpsDropdown != null) SetupFpsDropdown();
        LoadSettings();

        // Mengeset index awal dari dropdown setelah loading selesai
        if (fullscreenDropdown != null)
        {
            currentFullscreenIndex = fullscreenDropdown.value;
        }

        // Pastikan modal konfirmasi tersembunyi saat start
        if (confirmationModal != null)
        {
            confirmationModal.SetActive(false);
        }

        // Daftarkan listener UI secara aman (cek null)
        if (masterVolumeSlider != null) masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        if (sfxVolumeSlider != null) sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        if (uiVolumeSlider != null) uiVolumeSlider.onValueChanged.AddListener(SetUIVolume);
        
        if (fullscreenDropdown != null) fullscreenDropdown.onValueChanged.AddListener(SetFullscreen);
        if (fpsDropdown != null) fpsDropdown.onValueChanged.AddListener(SetFPS);
        if (vsyncToggle != null) vsyncToggle.onValueChanged.AddListener(SetVSync);

        // Cari tombol Back / Close secara dinamis dan hubungkan klik event-nya
        Transform backBtnTransform = FindDeepChild(transform, "BackButton");
        if (backBtnTransform == null) backBtnTransform = FindDeepChild(transform, "CloseButton");

        if (backBtnTransform != null)
        {
            Button btn = backBtnTransform.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveListener(ClosePanel);
                btn.onClick.AddListener(ClosePanel);
                Debug.Log("[SystemSettingsManager] Sukses menghubungkan tombol Back/Close ke ClosePanel secara otomatis.");
            }
        }
    }

    private void Update()
    {
        // Tutup settings panel jika menekan tombol ESC (Escape)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePanel();
        }
    }

    private void OnEnable()
    {
        // Pindai audio source lokal di scene yang aktif saat panel settings dibuka
        AutoAssignSceneAudioSources();
        LoadSettings();
    }

    private void AutoAssignSceneAudioSources()
    {
        // 1. Temukan local AudioSource BGM di scene aktif jika belum ter-assign
        if (musicSource == null)
        {
            GameObject bgmObj = GameObject.Find("BGM");
            if (bgmObj == null) bgmObj = GameObject.Find("Music");
            if (bgmObj == null) bgmObj = GameObject.Find("BGM Manager");
            
            if (bgmObj != null)
            {
                musicSource = bgmObj.GetComponent<AudioSource>();
                Debug.Log($"[SystemSettingsManager] Terdeteksi AudioSource BGM lokal di scene: {musicSource.gameObject.name}");
            }
        }

        // 2. Temukan local AudioSource ButtonSound di scene aktif jika belum ter-assign
        GameObject btnSoundObj = GameObject.Find("ButtonSound");
        if (btnSoundObj == null) btnSoundObj = GameObject.Find("Button Sound");
        if (btnSoundObj == null) btnSoundObj = GameObject.Find("ClickSound");
        
        if (btnSoundObj != null)
        {
            AudioSource btnSrc = btnSoundObj.GetComponent<AudioSource>();
            if (btnSrc != null && !uiSources.Contains(btnSrc))
            {
                uiSources.Add(btnSrc);
                Debug.Log($"[SystemSettingsManager] Terdeteksi AudioSource UI Klik lokal di scene: {btnSrc.gameObject.name}");
            }
        }
    }

    public void ClosePanel()
    {
        // Jika sedang dalam modal konfirmasi revert, batalkan dulu konfirmasinya
        if (confirmationModal != null && confirmationModal.activeSelf)
        {
            RevertChanges();
        }

        gameObject.SetActive(false);
        Debug.Log("[SystemSettingsManager] Panel settings ditutup.");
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

    #region Audio Settings & Auto-Save

    public void SetMasterVolume(float value)
    {
        ApplyMasterVolume(value);
        PlayerPrefs.SetFloat(MASTER_KEY, value);
        PlayerPrefs.Save();
    }

    private void ApplyMasterVolume(float value)
    {
        if (audioMixer != null)
        {
            float db = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
            audioMixer.SetFloat("MasterVolume", db);
        }
        else
        {
            AudioListener.volume = value;
        }
    }

    public void SetMusicVolume(float value)
    {
        ApplyMusicVolume(value);
        PlayerPrefs.SetFloat(MUSIC_KEY, value);
        PlayerPrefs.Save();
    }

    private void ApplyMusicVolume(float value)
    {
        if (audioMixer != null)
        {
            float db = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
            audioMixer.SetFloat("MusicVolume", db);
        }
        else
        {
            if (MusicManager.Instance != null)
            {
                MusicManager.Instance.SetVolume(value);
            }
            else if (musicSource != null)
            {
                musicSource.volume = value;
            }
        }
    }

    public void SetSFXVolume(float value)
    {
        ApplySFXVolume(value);
        PlayerPrefs.SetFloat(SFX_KEY, value);
        PlayerPrefs.Save();
    }

    private void ApplySFXVolume(float value)
    {
        if (audioMixer != null)
        {
            float db = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
            audioMixer.SetFloat("SFXVolume", db);
        }
        else
        {
            // Atur volume di SFXManager global jika ada
            if (SFXManager.instance != null && SFXManager.instance.sfxSource != null)
            {
                SFXManager.instance.sfxSource.volume = value;
            }

            foreach (var src in sfxSources)
            {
                if (src != null) src.volume = value;
            }
        }
    }

    public void SetUIVolume(float value)
    {
        ApplyUIVolume(value);
        PlayerPrefs.SetFloat(UI_KEY, value);
        PlayerPrefs.Save();
    }

    private void ApplyUIVolume(float value)
    {
        if (audioMixer != null)
        {
            float db = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
            audioMixer.SetFloat("UIVolume", db);
        }
        else
        {
            foreach (var src in uiSources)
            {
                if (src != null) src.volume = value;
            }
        }
    }

    #endregion

    #region Display Settings

    private void SetupFullscreenDropdown()
    {
        fullscreenDropdown.ClearOptions();
        fullscreenDropdown.AddOptions(new List<string>()
        {
            "Windowed",
            "Fullscreen"
        });
    }

    private void SetupFpsDropdown()
    {
        fpsDropdown.ClearOptions();
        fpsDropdown.AddOptions(new List<string>()
        {
            "30 FPS",
            "45 FPS",
            "60 FPS",
            "Unlimited"
        });
    }

    public void SetFullscreen(int index)
    {
        if (index == currentFullscreenIndex)
            return;

        pendingFullscreenIndex = index;
        ApplyFullscreen(index);
        ShowConfirmation();
    }

    private void ApplyFullscreen(int index)
    {
        bool fullscreen = (index == 1);
        Screen.fullScreen = fullscreen;
    }

    public void SetFPS(int index)
    {
        ApplyFPS(index);
        PlayerPrefs.SetInt(FPS_KEY, index);
        PlayerPrefs.Save();
    }

    private void ApplyFPS(int index)
    {
        int targetFps = 60; // default

        switch (index)
        {
            case 0:
                targetFps = 30;
                break;
            case 1:
                targetFps = 45;
                break;
            case 2:
                targetFps = 60;
                break;
            case 3:
                targetFps = -1; // Unlimited
                break;
        }

        Application.targetFrameRate = targetFps;
        Debug.Log($"[SystemSettings] Target FPS set to: {(targetFps == -1 ? "Unlimited" : targetFps.ToString())}");
    }

    public void SetVSync(bool enabled)
    {
        ApplyVSync(enabled);
        PlayerPrefs.SetInt(VSYNC_KEY, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void ApplyVSync(bool enabled)
    {
        QualitySettings.vSyncCount = enabled ? 1 : 0;
    }

    #endregion

    #region Confirmation Logic

    private void ShowConfirmation()
    {
        Debug.Log($"[SystemSettingsManager] ShowConfirmation dipanggil. countdownText null? {countdownText == null}, legacy null? {countdownLegacyText == null}");
        if (confirmationModal != null)
        {
            confirmationModal.SetActive(true);
        }

        if (countdownText != null)
        {
            countdownText.enabled = true; // Paksa aktifkan komponen teks agar dirender
            countdownText.color = Color.black; // Paksa warna teks menjadi hitam
        }
        if (countdownLegacyText != null)
        {
            countdownLegacyText.enabled = true;
            countdownLegacyText.color = Color.black;
        }

        if (countdownCoroutine != null)
        {
            StopCoroutine(countdownCoroutine);
        }

        countdownCoroutine = StartCoroutine(Countdown());
    }

    private IEnumerator Countdown()
    {
        float timer = COUNTDOWN_TIME;
        Debug.Log($"[SystemSettingsManager] Coroutine Countdown dimulai dengan timer: {timer}");

        while (timer > 0)
        {
            string timerStr = $"Accept ({Mathf.CeilToInt(timer)})";
            
            if (countdownText != null)
            {
                countdownText.enabled = true; // Pastikan komponen teks tetap aktif
                countdownText.text = timerStr;
                countdownText.color = Color.black; // Paksa warna teks menjadi hitam di setiap detik
            }
            if (countdownLegacyText != null)
            {
                countdownLegacyText.enabled = true;
                countdownLegacyText.text = timerStr;
                countdownLegacyText.color = Color.black;
            }

            yield return new WaitForSecondsRealtime(1f);
            timer--;
        }

        RevertChanges();
    }

    public void AcceptChanges()
    {
        currentFullscreenIndex = pendingFullscreenIndex;

        // Simpan ke PlayerPrefs setelah disetujui pemain
        PlayerPrefs.SetInt(FULLSCREEN_KEY, currentFullscreenIndex);
        PlayerPrefs.Save();

        if (confirmationModal != null)
        {
            confirmationModal.SetActive(false);
        }

        if (countdownCoroutine != null)
        {
            StopCoroutine(countdownCoroutine);
        }

        Debug.Log("[SystemSettings] Display changes ACCEPTED and SAVED.");
    }

    public void RevertChanges()
    {
        ApplyFullscreen(currentFullscreenIndex);

        // Kembalikan visual dropdown tanpa memicu event listener
        if (fullscreenDropdown != null)
        {
            fullscreenDropdown.SetValueWithoutNotify(currentFullscreenIndex);
        }

        if (confirmationModal != null)
        {
            confirmationModal.SetActive(false);
        }

        if (countdownCoroutine != null)
        {
            StopCoroutine(countdownCoroutine);
        }

        Debug.Log("[SystemSettings] Display changes REVERTED.");
    }

    #endregion

    #region Load Settings

    public void LoadSettings()
    {
        // 1. Ambil data tersimpan dari PlayerPrefs
        float masterVolume = PlayerPrefs.GetFloat(MASTER_KEY, 1f);
        float musicVolume = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        float sfxVolume = PlayerPrefs.GetFloat(SFX_KEY, 1f);
        float uiVolume = PlayerPrefs.GetFloat(UI_KEY, 1f);

        int fullscreen = PlayerPrefs.GetInt(FULLSCREEN_KEY, Screen.fullScreen ? 1 : 0);
        int targetFpsIndex = PlayerPrefs.GetInt(FPS_KEY, 2); // Default index 2 = 60 FPS
        bool vsync = PlayerPrefs.GetInt(VSYNC_KEY, 1) == 1;

        // 2. Set nilai visual pada komponen UI secara aman (Slider, Toggle, Dropdown)
        if (masterVolumeSlider != null) masterVolumeSlider.value = masterVolume;
        if (musicVolumeSlider != null) musicVolumeSlider.value = musicVolume;
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = sfxVolume;
        if (uiVolumeSlider != null) uiVolumeSlider.value = uiVolume;

        if (fullscreenDropdown != null) fullscreenDropdown.value = fullscreen;
        if (fpsDropdown != null) fpsDropdown.value = targetFpsIndex;
        if (vsyncToggle != null) vsyncToggle.isOn = vsync;

        // 3. Terapkan (Apply) ke Game Engine / Audio Mixer
        ApplyMasterVolume(masterVolume);
        ApplyMusicVolume(musicVolume);
        ApplySFXVolume(sfxVolume);
        ApplyUIVolume(uiVolume);

        ApplyFullscreen(fullscreen);
        ApplyFPS(targetFpsIndex);
        ApplyVSync(vsync);

        Debug.Log("[SystemSettings] Settings Loaded and Applied.");
    }

    #endregion

    #region Scene Navigation

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("HomeScreen");
    }

    public void ExitGame()
    {
        Debug.Log("[SystemSettings] Exiting Game...");
        Application.Quit();
    }

    #endregion

    #region Save/Load Game

    public void SaveGameManual()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveGameManual();
        }
    }

    public void LoadGameManual()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.LoadGame();
        }
    }

    #endregion

    private void AutoAssignUIElements()
    {
        // Cari slider volume di anak-anak panel secara rekursif
        if (masterVolumeSlider == null) masterVolumeSlider = FindComponentDeep<Slider>(transform, "Master");
        if (musicVolumeSlider == null) musicVolumeSlider = FindComponentDeep<Slider>(transform, "Music");
        if (sfxVolumeSlider == null) sfxVolumeSlider = FindComponentDeep<Slider>(transform, "SFX");
        if (uiVolumeSlider == null) uiVolumeSlider = FindComponentDeep<Slider>(transform, "UI");

        // Cari dropdown display secara rekursif
        if (fullscreenDropdown == null) fullscreenDropdown = FindComponentDeep<TMP_Dropdown>(transform, "Display");
        if (fullscreenDropdown == null) fullscreenDropdown = FindComponentDeep<TMP_Dropdown>(transform, "Fullscreen");
        if (fpsDropdown == null) fpsDropdown = FindComponentDeep<TMP_Dropdown>(transform, "FPS");

        // Cari toggle vsync secara rekursif
        if (vsyncToggle == null) vsyncToggle = FindComponentDeep<Toggle>(transform, "VSync");

        // Cari confirmation modal & countdown text
        if (confirmationModal == null)
        {
            Transform confirmTransform = FindDeepChild(transform, "ConfirmationModal");
            if (confirmTransform == null) confirmTransform = FindDeepChild(transform, "ConfirmationPanel");
            if (confirmTransform == null) confirmTransform = FindDeepChild(transform, "Confirmation");
            if (confirmTransform != null) confirmationModal = confirmTransform.gameObject;
        }

        if (confirmationModal != null)
        {
            Button[] buttons = confirmationModal.GetComponentsInChildren<Button>(true);
            Button acceptBtn = null;
            Button revertBtn = null;

            foreach (var btn in buttons)
            {
                string btnName = btn.gameObject.name.ToLower();
                if (btnName.Contains("accept") || btnName.Contains("yes") || btnName.Contains("confirm") || btnName.Contains("ok") || btnName.Contains("buttona") || btnName.Contains("btnaccept"))
                {
                    acceptBtn = btn;
                }
                else if (btnName.Contains("revert") || btnName.Contains("revent") || btnName.Contains("cancel") || btnName.Contains("no") || btnName.Contains("back") || btnName.Contains("buttonb") || btnName.Contains("btnrevert"))
                {
                    revertBtn = btn;
                }
            }

            // Fallback jika pencarian nama gagal: tombol ke-0 adalah Accept, tombol ke-1 adalah Revert
            if (acceptBtn == null && buttons.Length > 0) acceptBtn = buttons[0];
            if (revertBtn == null && buttons.Length > 1) revertBtn = buttons[1];

            // Pasang event click secara dinamis
            if (acceptBtn != null)
            {
                acceptBtn.onClick.RemoveListener(AcceptChanges);
                acceptBtn.onClick.AddListener(AcceptChanges);

                // Cari komponen teks di dalam tombol Accept untuk countdown
                if (countdownText == null)
                {
                    countdownText = acceptBtn.GetComponentInChildren<TMP_Text>(true);
                }
                if (countdownLegacyText == null)
                {
                    countdownLegacyText = acceptBtn.GetComponentInChildren<Text>(true);
                }
                Debug.Log($"[SystemSettingsManager] Sukses menghubungkan tombol Accept: {acceptBtn.gameObject.name}");
            }

            if (revertBtn != null)
            {
                revertBtn.onClick.RemoveListener(RevertChanges);
                revertBtn.onClick.AddListener(RevertChanges);
                Debug.Log($"[SystemSettingsManager] Sukses menghubungkan tombol Revert: {revertBtn.gameObject.name}");
            }
        }

        if (countdownText == null && countdownLegacyText == null)
        {
            countdownText = FindComponentDeep<TMP_Text>(transform, "Countdown");
            if (countdownText == null) countdownLegacyText = FindComponentDeep<Text>(transform, "Countdown");
        }

        // Cetak debug log untuk memverifikasi pencarian otomatis
        Debug.Log($"[SystemSettingsManager] Auto-assignment report:\n" +
                  $"- Master Volume: {(masterVolumeSlider != null ? masterVolumeSlider.gameObject.name + " (Parent: " + masterVolumeSlider.transform.parent.name + ")" : "NOT FOUND")}\n" +
                  $"- Music Volume: {(musicVolumeSlider != null ? musicVolumeSlider.gameObject.name + " (Parent: " + musicVolumeSlider.transform.parent.name + ")" : "NOT FOUND")}\n" +
                  $"- SFX Volume: {(sfxVolumeSlider != null ? sfxVolumeSlider.gameObject.name + " (Parent: " + sfxVolumeSlider.transform.parent.name + ")" : "NOT FOUND")}\n" +
                  $"- UI Volume: {(uiVolumeSlider != null ? uiVolumeSlider.gameObject.name + " (Parent: " + uiVolumeSlider.transform.parent.name + ")" : "NOT FOUND")}\n" +
                  $"- Fullscreen Dropdown: {(fullscreenDropdown != null ? fullscreenDropdown.gameObject.name + " (Parent: " + fullscreenDropdown.transform.parent.name + ")" : "NOT FOUND")}\n" +
                  $"- FPS Dropdown: {(fpsDropdown != null ? fpsDropdown.gameObject.name + " (Parent: " + fpsDropdown.transform.parent.name + ")" : "NOT FOUND")}\n" +
                  $"- VSync Toggle: {(vsyncToggle != null ? vsyncToggle.gameObject.name + " (Parent: " + vsyncToggle.transform.parent.name + ")" : "NOT FOUND")}");
    }

    private T FindComponentDeep<T>(Transform parent, string keyword) where T : Component
    {
        foreach (T comp in parent.GetComponentsInChildren<T>(true))
        {
            // 1. Cek nama GameObject komponen itu sendiri
            if (comp.gameObject.name.ToLower().Contains(keyword.ToLower()))
            {
                return comp;
            }

            // 2. Cek nama parent-nya
            if (comp.transform.parent != null && comp.transform.parent.name.ToLower().Contains(keyword.ToLower()))
            {
                return comp;
            }

            // 3. Cek jika ada komponen Text/TMP di parent atau sibling yang mengandung keyword
            Transform searchRoot = comp.transform.parent != null ? comp.transform.parent : comp.transform;
            foreach (var txt in searchRoot.GetComponentsInChildren<TMPro.TMP_Text>(true))
            {
                if (txt.text.ToLower().Contains(keyword.ToLower()))
                {
                    return comp;
                }
            }
            foreach (var txt in searchRoot.GetComponentsInChildren<UnityEngine.UI.Text>(true))
            {
                if (txt.text.ToLower().Contains(keyword.ToLower()))
                {
                    return comp;
                }
            }
        }
        return null;
    }
}