using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Audio Sources")]
    public AudioSource sourceA;
    public AudioSource sourceB;



    [Header("Settings")]
    public float fadeDuration = 1.5f;

    private AudioSource activeSource;
    private AudioSource inactiveSource;
    public AudioClip currentClip { get; private set; }

    private Coroutine fadeCoroutine;
    private float globalMusicVolume = 1f;

    private void Start()
    {
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        activeSource = sourceA;
        inactiveSource = sourceB;
    }

    public void PlayMusic(AudioClip targetClip)
    {
        if (targetClip == null || targetClip == currentClip)
            return;

        currentClip = targetClip;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        
        fadeCoroutine = StartCoroutine(CrossFade(targetClip));
    }

    private IEnumerator CrossFade(AudioClip newClip)
    {
        inactiveSource.clip = newClip;
        inactiveSource.volume = 0;
        inactiveSource.Play();

        float timer = 0;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float t = timer / fadeDuration;

            activeSource.volume = Mathf.Lerp(globalMusicVolume, 0f, t);
            inactiveSource.volume = Mathf.Lerp(0f, globalMusicVolume, t);

            yield return null;
        }

        activeSource.Stop();

        AudioSource temp = activeSource;
        activeSource = inactiveSource;
        inactiveSource = temp;

        activeSource.volume = globalMusicVolume;
        inactiveSource.volume = 0f;
    }

    public void SetVolume(float volume)
    {
        globalMusicVolume = volume;
        if (activeSource != null) activeSource.volume = volume;
    }

    public void StopMusic()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        if (sourceA != null) sourceA.Stop();
        if (sourceB != null) sourceB.Stop();
        currentClip = null;
    }
}