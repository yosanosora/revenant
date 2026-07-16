using UnityEngine;
using System.Collections;

public class AreaTransition : MonoBehaviour
{
    public CameraFollow cam;
    public float newMinX;
    public float newMaxX;
    public float newMinY = -5f;
    public float newMaxY = 5f;
    public Transform playerSpawnPoint;

    public GameObject fadePanel;
    public float fadeDuration = 1f;
    
    [Header("Optional: Change BGM")]
    public AudioClip nextAreaBGM;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(Transition(other.gameObject));
        }
    }

    IEnumerator Transition(GameObject player)
    {
        PlayerController playerMoveScript = player.GetComponent<PlayerController>();
        if (playerMoveScript != null)
        {
            playerMoveScript.StopMovement();
            playerMoveScript.enabled = false;
        }

        yield return StartCoroutine(Fade(1));

        player.transform.position = playerSpawnPoint.position;

        GameObject ally = GameObject.FindGameObjectWithTag("Ally");
        if (ally != null)
        {
            AllyAI allyAI = ally.GetComponent<AllyAI>();
            if (allyAI != null && allyAI.isCompanionActive)
            {
                ally.transform.position = playerSpawnPoint.position;
            }
        }

        if (cam == null)
        {
            cam = FindObjectOfType<CameraFollow>();
        }

        if (cam != null)
        {
            cam.minX = newMinX;
            cam.maxX = newMaxX;
            cam.minY = newMinY;
            cam.maxY = newMaxY;
        }
        else
        {
            Debug.LogWarning("CameraFollow belum di-assign di AreaTransition!");
        }

        if (nextAreaBGM != null && MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayMusic(nextAreaBGM);
        }

        yield return StartCoroutine(Fade(0));

        if (playerMoveScript != null) playerMoveScript.enabled = true;
    }

    IEnumerator Fade(float target)
    {
        if (UIReferences.instance == null || UIReferences.instance.fadePanel == null) yield break;
        CanvasGroup cg = UIReferences.instance.fadePanel.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = UIReferences.instance.fadePanel.AddComponent<CanvasGroup>();
        }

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