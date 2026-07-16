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
        SetupFullscreenDropdown();
        SetupFpsDropdown();
        LoadSettings();

        // Mengeset index awal dari dropdown setelah loading selesai
        currentFullscreenIndex = fullscreenDropdown.value;

        // Pastikan modal konfirmasi tersembunyi saat start
        if (confirmationModal != null)
        {
            confirmationModal.SetActive(false);
        }

        // Daftarkan listener UI agar secara otomatis menyimpan pengaturan ketika diubah
        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        uiVolumeSlider.onValueChanged.AddListener(SetUIVolume);
        
        fullscreenDropdown.onValueChanged.AddListener(SetFullscreen);
        fpsDropdown.onValueChanged.AddListener(SetFPS);
        vsyncToggle.onValueChanged.AddListener(SetVSync);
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
        Debug.Log($"[SystemSettingsManager] ShowConfirmation dipanggil. countdownText null? {countdownText == null}");
        if (confirmationModal != null)
        {
            confirmationModal.SetActive(true);
        }

        if (countdownText != null)
        {
            countdownText.enabled = true; // Paksa aktifkan komponen teks agar dirender
            countdownText.color = Color.black; // Paksa warna teks menjadi hitam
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
            if (countdownText != null)
            {
                countdownText.enabled = true; // Pastikan komponen teks tetap aktif
                countdownText.text = $"Accept ({Mathf.CeilToInt(timer)})";
                countdownText.color = Color.black; // Paksa warna teks menjadi hitam di setiap detik
                Debug.Log($"[SystemSettingsManager] Set text: '{countdownText.text}' pada GameObject: {countdownText.gameObject.name}");
            }
            else
            {
                Debug.LogWarning("[SystemSettingsManager] countdownText bernilai NULL di dalam coroutine!");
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
        fullscreenDropdown.SetValueWithoutNotify(currentFullscreenIndex);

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

        // 2. Set nilai visual pada komponen UI (Slider, Toggle, Dropdown)
        masterVolumeSlider.value = masterVolume;
        musicVolumeSlider.value = musicVolume;
        sfxVolumeSlider.value = sfxVolume;
        uiVolumeSlider.value = uiVolume;

        fullscreenDropdown.value = fullscreen;
        fpsDropdown.value = targetFpsIndex;
        vsyncToggle.isOn = vsync;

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
}