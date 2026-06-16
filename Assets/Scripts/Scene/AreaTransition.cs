using UnityEngine;
using System.Collections;

public class AreaTransition : MonoBehaviour
{
    public CameraFollow cam;
    public float newMinX;
    public float newMaxX;
    public Transform playerSpawnPoint;

    public GameObject fadePanel;
    public float fadeDuration = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(Transition());
        }
    }

    IEnumerator Transition()
    {
        yield return StartCoroutine(Fade(1));

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        player.transform.position = playerSpawnPoint.position;

        cam.minX = newMinX;
        cam.maxX = newMaxX;

        yield return StartCoroutine(Fade(0));
    }

    IEnumerator Fade(float target)
    {
        CanvasGroup cg = fadePanel.GetComponent<CanvasGroup>();

        float start = cg.alpha;
        float time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            cg.alpha = Mathf.Lerp(start, target, time / fadeDuration);
            yield return null;
        }

        cg.alpha = target;
    }
}