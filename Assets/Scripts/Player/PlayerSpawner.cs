using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject playerPrefab;
    
    [System.Serializable]
    public class AllySpawnData
    {
        public string characterName; // Misal: "Alden", "Eleanor", "Klaudia"
        public GameObject allyPrefab;
        public string requiredFlag;
    }

    [Header("Ally Spawn Settings")]
    public List<AllySpawnData> alliesToSpawn = new List<AllySpawnData>();
    
    [Tooltip("Default Spawn Name")]
    public string defaultSpawnName; 

    [Header("Testing")]
    [Tooltip("Centang HANYA PADA SATU SPAWNER untuk memaksanya jadi titik awal saat Play langsung di scene ini")]
    public bool isEditorDefaultSpawn = false;

    // Untuk melacak apakah game dijalankan langsung dari scene ini (bukan pindah dari scene lain)
    private static bool isEditorTestMode = false;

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
            isEditorTestMode = true; // Tandai bahwa kita sedang test play langsung di scene
        }

#if UNITY_EDITOR
        // Jika kita test play langsung di scene ini, override dengan spawn point yang dicentang isEditorDefaultSpawn
        if (isEditorTestMode && isEditorDefaultSpawn)
        {
            GameData.targetSpawnPoint = defaultSpawnName;
        }
#endif

        foreach (var allyData in alliesToSpawn)
        {
            if (allyData.allyPrefab != null && !string.IsNullOrEmpty(allyData.requiredFlag))
            {
                if (FlagManager.instance != null && FlagManager.instance.HasFlag(allyData.requiredFlag))
                {
                    bool isAlreadySpawned = false;
                    AllySetup[] allAllies = FindObjectsByType<AllySetup>(FindObjectsSortMode.None);
                    foreach (AllySetup existingAlly in allAllies)
                    {
                        if (existingAlly.data != null && existingAlly.data.characterName == allyData.characterName)
                        {
                            isAlreadySpawned = true;
                            break;
                        }
                    }

                    if (!isAlreadySpawned)
                    {
                        Instantiate(allyData.allyPrefab);
                    }
                }
            }
        }
    }
}