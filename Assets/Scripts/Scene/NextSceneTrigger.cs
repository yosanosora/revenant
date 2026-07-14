using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class NextSceneTrigger : MonoBehaviour
{
    public string sceneName;
    public string targetSpawnName;
    public GameObject loadingPanel;

    void Start()
    {
        if (UIReferences.instance != null && UIReferences.instance.loadingPanel != null)
            UIReferences.instance.loadingPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(LoadSceneAsync(other.gameObject));
        }
    }

    IEnumerator LoadSceneAsync(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        MonoBehaviour playerMoveScript = (MonoBehaviour)player.GetComponent("PlayerController");
        if (playerMoveScript != null) playerMoveScript.enabled = false;

        GameData.targetSpawnPoint = targetSpawnName;

        if (UIReferences.instance != null && UIReferences.instance.loadingPanel != null)
            UIReferences.instance.loadingPanel.SetActive(true);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        yield return new WaitForSeconds(2f);

        operation.allowSceneActivation = true;
    }
}