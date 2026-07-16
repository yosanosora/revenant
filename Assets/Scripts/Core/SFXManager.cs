using UnityEngine;

[System.Serializable]
public struct SoundEffect
{
    public string name;
    public AudioClip clip;
    [Range(0f, 1f)]
    public float volume;
}

public class SFXManager : MonoBehaviour
{
    public static SFXManager instance;

    [Tooltip("AudioSource yang digunakan untuk memainkan efek suara (One Shot).")]
    public AudioSource sfxSource;

    [Tooltip("Daftar efek suara. Bisa dipanggil lewat string nama dari script atau UnityEvent.")]
    public SoundEffect[] soundEffects;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySFX(string sfxName)
    {
        Debug.Log($"[SFXManager] PlaySFX dipanggil untuk '{sfxName}'");
        foreach (var sfx in soundEffects)
        {
            if (sfx.name == sfxName)
            {
                if (sfx.clip == null)
                {
                    Debug.LogWarning($"[SFXManager] Clip suara untuk '{sfxName}' belum dimasukkan (null)!");
                    return;
                }
                if (sfxSource == null)
                {
                    Debug.LogWarning("[SFXManager] sfxSource (AudioSource) belum di-assign di Inspector!");
                    return;
                }

                float vol = sfx.volume > 0 ? sfx.volume : 1f;
                sfxSource.PlayOneShot(sfx.clip, vol);
                Debug.Log($"[SFXManager] Sukses memainkan suara '{sfx.clip.name}' (Volume: {vol})");
                return;
            }
        }
        Debug.LogWarning("SFXManager: Sound effect '" + sfxName + "' tidak ditemukan!");
    }
}
