using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Audio Sources")]
    public AudioSource sourceA;
    public AudioSource sourceB;

    [Header("Music")]
    public AudioClip bgmArea1;
    public AudioClip bgmArea23;

    [Header("Settings")]
    public float fadeDuration = 1.5f;

    private AudioSource activeSource;
    private AudioSource inactiveSource;
    private AudioClip currentClip;

    private Coroutine fadeCoroutine;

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

    public void EnterArea(int areaID)
    {
        AudioClip targetClip = null;

        switch (areaID)
        {
            case 1:
                targetClip = bgmArea1;
                break;

            case 2:
            case 3:
                targetClip = bgmArea23;
                break;
        }

        if (targetClip == currentClip)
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

            activeSource.volume = Mathf.Lerp(1f, 0f, t);
            inactiveSource.volume = Mathf.Lerp(0f, 1f, t);

            yield return null;
        }

        activeSource.Stop();

        AudioSource temp = activeSource;
        activeSource = inactiveSource;
        inactiveSource = temp;

        activeSource.volume = 1f;
        inactiveSource.volume = 0f;
    }
}