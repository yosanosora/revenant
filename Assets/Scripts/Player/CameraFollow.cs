using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float minX;
    public float maxX;

    void LateUpdate()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            else
            {
                return; 
            }
        }

        float targetX = player.position.x;

        targetX = Mathf.Clamp(targetX, minX, maxX);

        transform.position = new Vector3(targetX, transform.position.y, transform.position.z);
    }
}