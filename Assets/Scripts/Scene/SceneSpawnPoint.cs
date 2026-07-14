using UnityEngine;

public class SceneSpawnPoint : MonoBehaviour
{
    public string spawnName;
    
    [Header("Camera Settings")]
    public CameraFollow cam;
    public float areaMinX;
    public float areaMaxX;
    public float areaMinY;
    public float areaMaxY;

    [Header("Area Music")]
    public AudioClip spawnBGM;

    void Start()
    {
        if (GameData.targetSpawnPoint == spawnName)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = transform.position;

                GameObject ally = GameObject.FindGameObjectWithTag("Ally");
                if (ally != null && ally.activeInHierarchy)
                {
                    AllyAI allyAI = ally.GetComponent<AllyAI>();
                    if (allyAI != null && allyAI.isCompanionActive)
                    {
                        ally.transform.position = transform.position;
                    }
                }
                
                if (cam != null)
                {
                    cam.minX = areaMinX;
                    cam.maxX = areaMaxX;
                    cam.minY = areaMinY;
                    cam.maxY = areaMaxY;
                    float clampedX = Mathf.Clamp(player.transform.position.x, areaMinX, areaMaxX);
                    float clampedY = Mathf.Clamp(player.transform.position.y, areaMinY, areaMaxY);
                    cam.transform.position = new Vector3(clampedX, clampedY, cam.transform.position.z);
                }

                if (spawnBGM != null && MusicManager.Instance != null)
                {
                    MusicManager.Instance.PlayMusic(spawnBGM);
                }

                MonoBehaviour playerMoveScript = (MonoBehaviour)player.GetComponent("PlayerController");
                if (playerMoveScript != null) playerMoveScript.enabled = true;
            }
        }
    }
}