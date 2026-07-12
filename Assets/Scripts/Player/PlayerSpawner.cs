using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject playerPrefab;
    
    [Header("Ally Spawn Settings")]
    public GameObject allyPrefab;
    public string allyRequiredFlag = "Alden_Joined";
    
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

        if (allyPrefab != null && !string.IsNullOrEmpty(allyRequiredFlag))
        {
            if (FlagManager.instance != null && FlagManager.instance.HasFlag(allyRequiredFlag))
            {
                GameObject ally = GameObject.FindGameObjectWithTag("Ally");
                if (ally == null)
                {
                    Instantiate(allyPrefab);
                }
            }
        }
    }
}