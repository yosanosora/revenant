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
            StartCoroutine(Transition(other.gameObject));
        }
    }

    IEnumerator Transition(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        MonoBehaviour playerMoveScript = (MonoBehaviour)player.GetComponent("PlayerController");
        if (playerMoveScript != null) playerMoveScript.enabled = false;

        yield return StartCoroutine(Fade(1));

        player.transform.position = playerSpawnPoint.position;
        cam.minX = newMinX;
        cam.maxX = newMaxX;

        yield return StartCoroutine(Fade(0));

        if (playerMoveScript != null) playerMoveScript.enabled = true;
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