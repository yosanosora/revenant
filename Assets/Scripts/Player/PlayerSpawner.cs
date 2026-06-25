using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject playerPrefab;
    
    [Tooltip("Default Spawn Name")]
    public string defaultSpawnName; 

    void Awake()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Instantiate(playerPrefab);
        }

        if (string.IsNullOrEmpty(GameData.targetSpawnPoint))
        {
            GameData.targetSpawnPoint = defaultSpawnName;
        }
    }
}