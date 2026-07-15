using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject playerPrefab;
    
    [Header("Ally Spawn Settings")]
    public GameObject allyPrefab;
    public string allyRequiredFlag = "Alden_Joined";
    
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