using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashScreen : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeInDuration = 1.5f;
    public float displayTime = 1.5f;
    public float fadeOutDuration = 1.5f;
    public string nextSceneName = "HomeScreen";

    void Start()
    {
        StartCoroutine(PlaySplash());
    }

    IEnumerator PlaySplash()
    {
        float t = 0;
        while (t < fadeInDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = t / fadeInDuration;
            yield return null;
        }

        yield return new WaitForSeconds(displayTime);

        t = 0;
        while (t < fadeOutDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = 1 - (t / fadeOutDuration);
            yield return null;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}