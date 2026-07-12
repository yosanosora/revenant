using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    [Header("Follow Settings")]
    public float smoothTimeY = 0.2f;
    public float verticalDeadZone = 1.5f;

    [Header("Camera Bounds")]
    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -5f;
    public float maxY = 5f;

    private float targetY;
    private float velocityY = 0f;

    void Start()
    {
        targetY = transform.position.y;
    }

    void LateUpdate()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
                targetY = player.position.y;
            }
            else
            {
                return; 
            }
        }

        float targetX = player.position.x;
        
        float playerY = player.position.y;
        if (playerY > targetY + verticalDeadZone)
        {
            targetY = playerY - verticalDeadZone;
        }
        else if (playerY < targetY - verticalDeadZone)
        {
            targetY = playerY + verticalDeadZone;
        }

        targetY = Mathf.Clamp(targetY, minY, maxY);

        float currentY = transform.position.y;
        float smoothedY = Mathf.SmoothDamp(currentY, targetY, ref velocityY, smoothTimeY);

        float clampedX = Mathf.Clamp(targetX, minX, maxX);
        float clampedY = Mathf.Clamp(smoothedY, minY, maxY);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 center = new Vector3((minX + maxX) / 2f, (minY + maxY) / 2f, transform.position.z);
        Vector3 size = new Vector3(maxX - minX, maxY - minY, 1f);
        Gizmos.DrawWireCube(center, size);

        float drawY = Application.isPlaying ? targetY : transform.position.y;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            new Vector3(transform.position.x - 2f, drawY + verticalDeadZone, transform.position.z),
            new Vector3(transform.position.x + 2f, drawY + verticalDeadZone, transform.position.z)
        );
        Gizmos.DrawLine(
            new Vector3(transform.position.x - 2f, drawY - verticalDeadZone, transform.position.z),
            new Vector3(transform.position.x + 2f, drawY - verticalDeadZone, transform.position.z)
        );
    }
}