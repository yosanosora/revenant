using UnityEngine;

public class SceneSpawnPoint : MonoBehaviour
{
    public string spawnName;
    
    [Header("Camera Settings")]
    public CameraFollow cam;
    public float areaMinX;
    public float areaMaxX;

    void Start()
    {
        if (GameData.targetSpawnPoint == spawnName)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = transform.position;
                
                if (cam != null)
                {
                    cam.minX = areaMinX;
                    cam.maxX = areaMaxX;

                    float clampedX = Mathf.Clamp(player.transform.position.x, areaMinX, areaMaxX);
                    cam.transform.position = new Vector3(clampedX, cam.transform.position.y, cam.transform.position.z);
                }

                MonoBehaviour playerMoveScript = (MonoBehaviour)player.GetComponent("PlayerController");
                if (playerMoveScript != null) playerMoveScript.enabled = true;
            }
        }
    }
}