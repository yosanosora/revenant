using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    [Header("Follow Settings")]
    public float smoothTimeY = 0.2f;
    public float verticalDeadZone = 1.5f;

    [Header("Cutscene Settings")]
    [Tooltip("Jika diisi, kamera akan mengikuti target ini alih-alih pemain.")]
    public Transform overrideTarget;
    [Tooltip("Waktu pergerakan kamera saat cutscene (semakin besar semakin lambat/sinematik)")]
    public float cutsceneSmoothTime = 1.0f;

    [Header("Camera Bounds")]
    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -5f;
    public float maxY = 5f;

    private float targetY;
    private float velocityY = 0f;
    private float velocityX = 0f;

    void Start()
    {
        targetY = transform.position.y;
    }

    void LateUpdate()
    {
        Transform activeTarget = overrideTarget != null ? overrideTarget : player;

        if (activeTarget == null)
        {
            if (overrideTarget == null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    player = playerObj.transform;
                    activeTarget = player;
                    targetY = activeTarget.position.y;
                }
                else
                {
                    return; 
                }
            }
            else
            {
                return;
            }
        }

        if (overrideTarget != null)
        {
            // --- CUTSCENE MODE ---
            float desiredX = activeTarget.position.x;
            float desiredY = activeTarget.position.y;

            desiredX = Mathf.Clamp(desiredX, minX, maxX);
            desiredY = Mathf.Clamp(desiredY, minY, maxY);

            float currentX = Mathf.Clamp(transform.position.x, minX, maxX);
            float currentY = Mathf.Clamp(transform.position.y, minY, maxY);

            float smoothedX = Mathf.SmoothDamp(currentX, desiredX, ref velocityX, cutsceneSmoothTime);
            float smoothedY = Mathf.SmoothDamp(currentY, desiredY, ref velocityY, cutsceneSmoothTime);

            transform.position = new Vector3(smoothedX, smoothedY, transform.position.z);
            
            targetY = smoothedY;
        }
        else
        {
            // --- PLAYER MODE ---
            float targetX = activeTarget.position.x;
            float playerY = activeTarget.position.y;
            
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