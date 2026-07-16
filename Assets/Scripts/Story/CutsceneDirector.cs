using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CutsceneDirector : MonoBehaviour
{
    public static CutsceneDirector instance;
    private Image fadeImage;

    [System.Serializable]
    public struct StandardReaction
    {
        public string reactionName;
        public GameObject prefab;
    }

    [Header("Standard Reactions")]
    [Tooltip("Daftar pop-up reaksi standar (misal: 'kaget' -> prefab '!'). Bisa dipanggil oleh NPC mana saja.")]
    public StandardReaction[] standardReactions;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    public GameObject GetReactionPrefab(string reactionName)
    {
        foreach (var r in standardReactions)
        {
            if (r.reactionName == reactionName) return r.prefab;
        }
        return null;
    }

    private void SetupFadeScreen()
    {
        if (fadeImage != null) return;

        GameObject canvasObj = new GameObject("CutsceneFadeCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999; 

        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject imgObj = new GameObject("FadeImage");
        imgObj.transform.SetParent(canvasObj.transform, false);
        
        fadeImage = imgObj.AddComponent<Image>();
        fadeImage.color = new Color(0, 0, 0, 0);
        fadeImage.raycastTarget = true;
        
        RectTransform rt = fadeImage.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    public void FadeOut(float duration)
    {
        SetupFadeScreen();
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(1f, duration));
    }

    public void FadeIn(float duration)
    {
        SetupFadeScreen();
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(0f, duration));
    }

    private IEnumerator FadeRoutine(float targetAlpha, float duration)
    {
        if (fadeImage != null) fadeImage.raycastTarget = true;

        Color color = fadeImage.color;
        float startAlpha = color.a;
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = targetAlpha;
        fadeImage.color = color;

        if (targetAlpha <= 0f && fadeImage != null)
        {
            fadeImage.raycastTarget = false;
        }
    }

    public void SetCameraTarget(Transform target)
    {
        CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
        {
            cam.overrideTarget = target;
        }
    }

    public void SetCameraBoundsFromTransition(AreaTransition transition)
    {
        CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null && transition != null)
        {
            cam.minX = transition.newMinX;
            cam.maxX = transition.newMaxX;
            cam.minY = transition.newMinY;
            cam.maxY = transition.newMaxY;
        }
    }

    public void ResetCamera()
    {
        CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
        {
            cam.overrideTarget = null;
        }
    }

    public void LockPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            PlayerController pc = playerObj.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.StopMovement();
                pc.enabled = false;
            }
        }
    }

    public void UnlockPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            PlayerController pc = playerObj.GetComponent<PlayerController>();
            if (pc != null) pc.enabled = true;
        }
    }

    public void TeleportPlayerTo(Transform targetPoint)
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            PlayerController pc = playerObj.GetComponent<PlayerController>();
            if (pc != null) pc.TeleportTo(targetPoint);
        }
    }

    public void MovePlayerTo(Transform targetPoint)
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            PlayerController pc = playerObj.GetComponent<PlayerController>();
            if (pc != null) pc.CutsceneMoveTo(targetPoint);
        }
    }

    public void SetFlag(string flagId)
    {
        if (FlagManager.instance != null && !string.IsNullOrEmpty(flagId))
        {
            FlagManager.instance.SetFlag(flagId);
        }
    }

    public void LockSave()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.isSaveLocked = true;
        }
    }

    public void UnlockSave()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.isSaveLocked = false;
        }
    }

    public void LoadScene(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
    }
}
